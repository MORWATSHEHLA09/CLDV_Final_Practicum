using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;
using EcommerceRealtimeSystem.Models;

namespace EcommerceRealtimeSystem.Services
{
    public class CosmosDbService : ICosmosDbService
    {
        private readonly Container _container;

        public CosmosDbService(CosmosClient cosmosClient, string databaseName, string containerName)
        {
            _container = cosmosClient.GetContainer(databaseName, containerName);
        }

        public async Task<IEnumerable<ProcessedOrder>> GetOrdersAsync(string queryString)
        {
            var query = _container.GetItemQueryIterator<ProcessedOrder>(new QueryDefinition(queryString));
            var results = new List<ProcessedOrder>();

            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response.ToList());
            }

            return results;
        }

        public async Task<ProcessedOrder> GetOrderAsync(string id)
        {
            try
            {
                var response = await _container.ReadItemAsync<ProcessedOrder>(id, new PartitionKey(id));
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task AddOrderAsync(ProcessedOrder order)
        {
            await _container.CreateItemAsync(order, new PartitionKey(order.CustomerId));
        }

        public async Task UpdateOrderAsync(string id, ProcessedOrder order)
        {
            await _container.UpsertItemAsync(order, new PartitionKey(order.CustomerId));
        }

        public async Task DeleteOrderAsync(string id)
        {
            await _container.DeleteItemAsync<ProcessedOrder>(id, new PartitionKey(id));
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var dashboard = new DashboardViewModel();

            try
            {
                // Get recent orders
                var recentOrdersQuery = _container.GetItemLinqQueryable<ProcessedOrder>()
                    .OrderByDescending(o => o.ProcessedTimestamp)
                    .Take(10)
                    .ToFeedIterator();

                if (recentOrdersQuery.HasMoreResults)
                {
                    dashboard.RecentOrders = (await recentOrdersQuery.ReadNextAsync()).ToList();
                }

                // Get aggregated data using SQL query
                var query = @"
                    SELECT 
                        COUNT(1) as totalOrders,
                        SUM(c.finalAmount) as totalRevenue,
                        SUM(CASE WHEN c.isHighValue = true THEN 1 ELSE 0 END) as highValueOrders,
                        AVG(c.finalAmount) as avgOrderValue
                    FROM c";

                var aggregatedQuery = _container.GetItemQueryIterator<dynamic>(new QueryDefinition(query));
                if (aggregatedQuery.HasMoreResults)
                {
                    var aggregatedResult = (await aggregatedQuery.ReadNextAsync()).FirstOrDefault();
                    if (aggregatedResult != null)
                    {
                        dashboard.TotalOrders = aggregatedResult.totalOrders ?? 0;
                        dashboard.TotalRevenue = aggregatedResult.totalRevenue ?? 0;
                        dashboard.HighValueOrders = aggregatedResult.highValueOrders ?? 0;
                        dashboard.AverageOrderValue = aggregatedResult.avgOrderValue ?? 0;
                    }
                }

                // Get orders by category
                var categoryQuery = @"
                    SELECT c.category, COUNT(1) as count 
                    FROM c 
                    GROUP BY c.category";

                var categoryIterator = _container.GetItemQueryIterator<dynamic>(new QueryDefinition(categoryQuery));
                while (categoryIterator.HasMoreResults)
                {
                    var categoryResults = await categoryIterator.ReadNextAsync();
                    foreach (var item in categoryResults)
                    {
                        dashboard.OrdersByCategory[item.category] = item.count;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error or handle appropriately
                Console.WriteLine($"Error retrieving dashboard data: {ex.Message}");
            }

            return dashboard;
        }

        public async Task<IEnumerable<ProcessedOrder>> GetOrdersByCustomerAsync(string customerId)
        {
            var results = new List<ProcessedOrder>();

            try
            {
                var query = _container.GetItemLinqQueryable<ProcessedOrder>()
                    .Where(o => o.CustomerId == customerId)
                    .OrderByDescending(o => o.ProcessedTimestamp)
                    .ToFeedIterator();

                while (query.HasMoreResults)
                {
                    var response = await query.ReadNextAsync();
                    results.AddRange(response.ToList());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving orders for customer {customerId}: {ex.Message}");
            }

            return results;
        }
    }
}