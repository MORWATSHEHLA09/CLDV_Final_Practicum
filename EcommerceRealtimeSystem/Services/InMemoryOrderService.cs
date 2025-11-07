using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcommerceRealtimeSystem.Models;

namespace EcommerceRealtimeSystem.Services
{
    public class InMemoryOrderService : IOrderService
    {
        private readonly List<ProcessedOrder> _orders = new List<ProcessedOrder>();
        private readonly object _lock = new object();
        private readonly Random _random = new Random();

        public InMemoryOrderService()
        {
            // Initialize with some sample data
            InitializeSampleData();
        }

        private void InitializeSampleData()
        {
            var products = new[] { "Laptop", "Smartphone", "Tablet", "Headphones", "Monitor" };
            var categories = new[] { "Electronics", "Computers", "Mobile", "Accessories" };

            for (int i = 0; i < 50; i++)
            {
                var quantity = _random.Next(1, 5);
                var unitPrice = _random.Next(50, 2000);
                var totalAmount = quantity * unitPrice;
                var discount = quantity > 2 ? totalAmount * 0.1m : 0;
                var finalAmount = totalAmount - discount;

                _orders.Add(new ProcessedOrder
                {
                    Id = Guid.NewGuid().ToString(),
                    CustomerId = $"CUST{_random.Next(1000, 9999)}",
                    ProductId = $"PROD{_random.Next(100, 999)}",
                    ProductName = products[_random.Next(products.Length)],
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    TotalAmount = totalAmount,
                    FinalAmount = finalAmount,
                    DiscountApplied = discount,
                    Category = categories[_random.Next(categories.Length)],
                    IsHighValue = finalAmount > 500,
                    OrderTimestamp = DateTime.UtcNow.AddHours(-_random.Next(1, 168)), // Last 7 days
                    ProcessedTimestamp = DateTime.UtcNow.AddHours(-_random.Next(1, 168)),
                    ProcessingTimeMs = _random.Next(50, 200)
                });
            }
        }

        public Task<IEnumerable<ProcessedOrder>> GetOrdersAsync()
        {
            lock (_lock)
            {
                return Task.FromResult(_orders.OrderByDescending(o => o.ProcessedTimestamp).AsEnumerable());
            }
        }

        public Task<ProcessedOrder> GetOrderAsync(string id)
        {
            lock (_lock)
            {
                var order = _orders.FirstOrDefault(o => o.Id == id);
                return Task.FromResult(order);
            }
        }

        public Task AddOrderAsync(ProcessedOrder order)
        {
            lock (_lock)
            {
                _orders.Add(order);
                return Task.CompletedTask;
            }
        }

        public Task UpdateOrderAsync(string id, ProcessedOrder order)
        {
            lock (_lock)
            {
                var existingOrder = _orders.FirstOrDefault(o => o.Id == id);
                if (existingOrder != null)
                {
                    _orders.Remove(existingOrder);
                    _orders.Add(order);
                }
                return Task.CompletedTask;
            }
        }

        public Task DeleteOrderAsync(string id)
        {
            lock (_lock)
            {
                var order = _orders.FirstOrDefault(o => o.Id == id);
                if (order != null)
                {
                    _orders.Remove(order);
                }
                return Task.CompletedTask;
            }
        }

        public Task<DashboardViewModel> GetDashboardDataAsync()
        {
            lock (_lock)
            {
                var recentOrders = _orders
                    .OrderByDescending(o => o.ProcessedTimestamp)
                    .Take(10)
                    .ToList();

                var totalOrders = _orders.Count;
                var totalRevenue = _orders.Sum(o => o.FinalAmount);
                var highValueOrders = _orders.Count(o => o.IsHighValue);
                var averageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0;

                var ordersByCategory = _orders
                    .GroupBy(o => o.Category)
                    .ToDictionary(g => g.Key, g => g.Count());

                var dashboard = new DashboardViewModel
                {
                    TotalOrders = totalOrders,
                    TotalRevenue = totalRevenue,
                    HighValueOrders = highValueOrders,
                    AverageOrderValue = averageOrderValue,
                    RecentOrders = recentOrders,
                    OrdersByCategory = ordersByCategory
                };

                return Task.FromResult(dashboard);
            }
        }

        public Task<IEnumerable<ProcessedOrder>> GetOrdersByCustomerAsync(string customerId)
        {
            lock (_lock)
            {
                var customerOrders = _orders
                    .Where(o => o.CustomerId == customerId)
                    .OrderByDescending(o => o.ProcessedTimestamp)
                    .AsEnumerable();

                return Task.FromResult(customerOrders);
            }
        }

        public Task<int> GetTotalOrdersCountAsync()
        {
            lock (_lock)
            {
                return Task.FromResult(_orders.Count);
            }
        }

        public Task<decimal> GetTotalRevenueAsync()
        {
            lock (_lock)
            {
                return Task.FromResult(_orders.Sum(o => o.FinalAmount));
            }
        }
    }
}