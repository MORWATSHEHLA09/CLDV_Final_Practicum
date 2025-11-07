using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.EventHubs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using EcommerceRealtimeSystem.Models;

namespace EcommerceRealtimeSystem.AzureFunctions
{
    public static class ProcessEcommerceData
    {
        // In a real scenario, you'd store this in Azure Storage or send to another service
        private static readonly List<ProcessedOrder> _processedOrders = new List<ProcessedOrder>();

        [FunctionName("ProcessEcommerceData")]
        public static async Task Run(
            [EventHubTrigger("raw-events", Connection = "EventHubConnection")] EventData[] events,
            ILogger log)
        {
            var exceptions = new List<Exception>();

            foreach (EventData eventData in events)
            {
                try
                {
                    string messageBody = Encoding.UTF8.GetString(eventData.Body.Array, eventData.Body.Offset, eventData.Body.Count);

                    log.LogInformation($"Processing message: {messageBody}");

                    // Process the order
                    var processedOrder = await ProcessOrderAsync(messageBody, log);

                    // In a real application, you would:
                    // 1. Store in Azure Storage Table
                    // 2. Send to another service
                    // 3. Call a webhook to update the main application

                    // For demo purposes, we'll just log it
                    log.LogInformation($"Successfully processed order for customer: {processedOrder.CustomerId}, Amount: {processedOrder.FinalAmount}");

                    // Store in memory (not persistent, but works for demo)
                    lock (_processedOrders)
                    {
                        _processedOrders.Add(processedOrder);
                    }

                    // You could also call your web app's API to update the data
                    await NotifyWebAppAsync(processedOrder, log);

                    await Task.Yield();
                }
                catch (Exception e)
                {
                    exceptions.Add(e);
                }
            }

            if (exceptions.Count > 1)
                throw new AggregateException(exceptions);

            if (exceptions.Count == 1)
                throw exceptions.Single();
        }

        private static async Task<ProcessedOrder> ProcessOrderAsync(string rawMessage, ILogger log)
        {
            var rawOrder = JsonConvert.DeserializeObject<RawOrder>(rawMessage);
            var startTime = DateTime.UtcNow;

            // Simulate processing time
            await Task.Delay(CalculateProcessingDelay(rawOrder.Quantity));

            // Business logic for processing
            var totalAmount = rawOrder.Quantity * rawOrder.UnitPrice;

            // Apply discount for bulk orders
            decimal discount = 0;
            if (rawOrder.Quantity > 10)
                discount = totalAmount * 0.1m; // 10% discount for bulk
            else if (rawOrder.Quantity > 5)
                discount = totalAmount * 0.05m; // 5% discount

            var finalAmount = totalAmount - discount;
            var isHighValue = finalAmount > 500;

            var processedOrder = new ProcessedOrder
            {
                Id = Guid.NewGuid().ToString(),
                CustomerId = rawOrder.CustomerId,
                ProductId = rawOrder.ProductId,
                ProductName = rawOrder.ProductName,
                Quantity = rawOrder.Quantity,
                UnitPrice = rawOrder.UnitPrice,
                TotalAmount = totalAmount,
                OrderTimestamp = rawOrder.OrderTimestamp,
                Category = rawOrder.Category,
                IsHighValue = isHighValue,
                DiscountApplied = discount,
                FinalAmount = finalAmount,
                ProcessingTimeMs = (DateTime.UtcNow - startTime).TotalMilliseconds
            };

            return processedOrder;
        }

        private static async Task NotifyWebAppAsync(ProcessedOrder order, ILogger log)
        {
            try
            {
                // In a real implementation, you would call your web app's API
                // to notify it of the new order so it can update its data store

                // Example using HttpClient (you would need to configure the URL):
                /*
                using var httpClient = new HttpClient();
                var webAppUrl = Environment.GetEnvironmentVariable("WebAppApiUrl");
                var content = new StringContent(JsonConvert.SerializeObject(order), Encoding.UTF8, "application/json");
                await httpClient.PostAsync($"{webAppUrl}/api/orders", content);
                */

                log.LogInformation($"Order {order.Id} ready for web app sync");
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Error notifying web app");
            }
        }

        private static int CalculateProcessingDelay(int quantity)
        {
            // Simulate variable processing time based on order complexity
            return Math.Min(quantity * 10, 500); // Max 500ms delay
        }

        // Method to get processed orders (for testing/demo purposes)
        public static IReadOnlyList<ProcessedOrder> GetProcessedOrders()
        {
            lock (_processedOrders)
            {
                return _processedOrders.AsReadOnly();
            }
        }
    }
}