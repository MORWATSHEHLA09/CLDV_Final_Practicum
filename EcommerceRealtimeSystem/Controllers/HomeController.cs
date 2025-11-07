using Microsoft.AspNetCore.Mvc;
using EcommerceRealtimeSystem.Services;
using EcommerceRealtimeSystem.Models;

namespace EcommerceRealtimeSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IOrderService orderService, ILogger<HomeController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var dashboardData = await _orderService.GetDashboardDataAsync();
                return View(dashboardData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard data");
                return View(new DashboardViewModel());
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }

        // New action to simulate real-time data updates
        [HttpPost]
        public async Task<IActionResult> AddSampleOrder()
        {
            try
            {
                var random = new Random();
                var products = new[] { "Laptop", "Smartphone", "Tablet", "Headphones", "Monitor", "Keyboard", "Mouse", "Printer" };
                var categories = new[] { "Electronics", "Computers", "Mobile", "Accessories", "Home Office" };

                var quantity = random.Next(1, 8);
                var unitPrice = random.Next(50, 2000);
                var totalAmount = quantity * unitPrice;

                // Apply discount logic
                decimal discount = 0;
                if (quantity > 10)
                    discount = totalAmount * 0.1m;
                else if (quantity > 5)
                    discount = totalAmount * 0.05m;
                else if (quantity > 2)
                    discount = totalAmount * 0.02m;

                var finalAmount = totalAmount - discount;
                var isHighValue = finalAmount > 500;

                var newOrder = new ProcessedOrder
                {
                    Id = Guid.NewGuid().ToString(),
                    CustomerId = $"CUST{random.Next(1000, 9999)}",
                    ProductId = $"PROD{random.Next(100, 999)}",
                    ProductName = products[random.Next(products.Length)],
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    TotalAmount = totalAmount,
                    FinalAmount = finalAmount,
                    DiscountApplied = discount,
                    Category = categories[random.Next(categories.Length)],
                    IsHighValue = isHighValue,
                    OrderTimestamp = DateTime.UtcNow.AddMinutes(-random.Next(0, 60)), // Random time in last hour
                    ProcessedTimestamp = DateTime.UtcNow,
                    ProcessingTimeMs = random.Next(50, 300)
                };

                await _orderService.AddOrderAsync(newOrder);

                TempData["Message"] = $"New order added! {newOrder.ProductName} for ${newOrder.FinalAmount}";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding sample order");
                TempData["Error"] = "Error adding sample order";
                return RedirectToAction("Index");
            }
        }

        // Add action to generate multiple orders at once
        [HttpPost]
        public async Task<IActionResult> GenerateBulkOrders(int count = 10)
        {
            try
            {
                var random = new Random();
                var products = new[] { "Laptop", "Smartphone", "Tablet", "Headphones", "Monitor", "Keyboard", "Mouse", "Printer" };
                var categories = new[] { "Electronics", "Computers", "Mobile", "Accessories", "Home Office" };

                for (int i = 0; i < count; i++)
                {
                    var quantity = random.Next(1, 8);
                    var unitPrice = random.Next(50, 2000);
                    var totalAmount = quantity * unitPrice;

                    decimal discount = 0;
                    if (quantity > 10)
                        discount = totalAmount * 0.1m;
                    else if (quantity > 5)
                        discount = totalAmount * 0.05m;
                    else if (quantity > 2)
                        discount = totalAmount * 0.02m;

                    var finalAmount = totalAmount - discount;
                    var isHighValue = finalAmount > 500;

                    var newOrder = new ProcessedOrder
                    {
                        Id = Guid.NewGuid().ToString(),
                        CustomerId = $"CUST{random.Next(1000, 9999)}",
                        ProductId = $"PROD{random.Next(100, 999)}",
                        ProductName = products[random.Next(products.Length)],
                        Quantity = quantity,
                        UnitPrice = unitPrice,
                        TotalAmount = totalAmount,
                        FinalAmount = finalAmount,
                        DiscountApplied = discount,
                        Category = categories[random.Next(categories.Length)],
                        IsHighValue = isHighValue,
                        OrderTimestamp = DateTime.UtcNow.AddHours(-random.Next(0, 24)), // Random time in last 24 hours
                        ProcessedTimestamp = DateTime.UtcNow,
                        ProcessingTimeMs = random.Next(50, 300)
                    };

                    await _orderService.AddOrderAsync(newOrder);
                }

                TempData["Message"] = $"Successfully generated {count} new orders!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating bulk orders");
                TempData["Error"] = "Error generating bulk orders";
                return RedirectToAction("Index");
            }
        }
    }
}