using System;
using System.Threading.Tasks;
using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Producer;
using Newtonsoft.Json;
using EcommerceRealtimeSystem.Models;

namespace EcommerceRealtimeSystem.LoadTest
{
    public class EventHubLoader
    {
        private readonly EventHubProducerClient _producerClient;
        private readonly string[] _products = {
            "Laptop", "Smartphone", "Tablet", "Headphones", "Monitor",
            "Keyboard", "Mouse", "Printer", "Camera", "Smartwatch"
        };

        private readonly string[] _categories = {
            "Electronics", "Computers", "Mobile", "Accessories", "Home"
        };

        public EventHubLoader(string connectionString, string eventHubName)
        {
            _producerClient = new EventHubProducerClient(connectionString, eventHubName);
        }

        public async Task GenerateLoadAsync(int numberOfEvents, int batchSize = 100)
        {
            var random = new Random();
            var sentEvents = 0;

            while (sentEvents < numberOfEvents)
            {
                var currentBatchSize = Math.Min(batchSize, numberOfEvents - sentEvents);
                await SendBatchAsync(currentBatchSize, random);
                sentEvents += currentBatchSize;

                Console.WriteLine($"Sent {sentEvents}/{numberOfEvents} events...");

                // Random delay between batches to simulate real traffic
                await Task.Delay(random.Next(100, 500));
            }

            Console.WriteLine($"Load test completed. Sent {sentEvents} events.");
        }

        private async Task SendBatchAsync(int batchSize, Random random)
        {
            using EventDataBatch eventBatch = await _producerClient.CreateBatchAsync();

            for (int i = 0; i < batchSize; i++)
            {
                var order = new RawOrder
                {
                    CustomerId = $"CUST{random.Next(1000, 9999)}",
                    ProductId = $"PROD{random.Next(100, 999)}",
                    ProductName = _products[random.Next(_products.Length)],
                    Quantity = random.Next(1, 20),
                    UnitPrice = random.Next(50, 2000),
                    Category = _categories[random.Next(_categories.Length)]
                };

                var eventData = new EventData(System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(order)));

                if (!eventBatch.TryAdd(eventData))
                {
                    throw new Exception($"Event {i} is too large for the batch and cannot be sent.");
                }
            }

            await _producerClient.SendAsync(eventBatch);
        }

        public async Task ContinuousLoadAsync(int eventsPerSecond, int durationMinutes)
        {
            var random = new Random();
            var endTime = DateTime.UtcNow.AddMinutes(durationMinutes);
            var eventsSent = 0;

            Console.WriteLine($"Starting continuous load: {eventsPerSecond} events/sec for {durationMinutes} minutes");

            while (DateTime.UtcNow < endTime)
            {
                var batchSize = random.Next(eventsPerSecond / 2, eventsPerSecond * 2);
                await SendBatchAsync(batchSize, random);
                eventsSent += batchSize;

                Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] Sent {batchSize} events (Total: {eventsSent})");

                // Wait for approximately 1 second
                await Task.Delay(1000);
            }

            Console.WriteLine($"Continuous load test completed. Total events sent: {eventsSent}");
        }

        public async Task DisposeAsync()
        {
            await _producerClient.DisposeAsync();
        }
    }
}