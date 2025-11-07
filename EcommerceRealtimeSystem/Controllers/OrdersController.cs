using Microsoft.AspNetCore.Mvc;
using EcommerceRealtimeSystem.Services;
using EcommerceRealtimeSystem.Models;

namespace EcommerceRealtimeSystem.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var orders = await _orderService.GetOrdersAsync();
                return View(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders");
                return View(new List<ProcessedOrder>());
            }
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var order = await _orderService.GetOrderAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        public async Task<IActionResult> Customer(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
            {
                return NotFound();
            }

            var orders = await _orderService.GetOrdersByCustomerAsync(customerId);
            ViewBag.CustomerId = customerId;
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _orderService.DeleteOrderAsync(id);
                TempData["Message"] = "Order deleted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order");
                TempData["Error"] = "Error deleting order";
            }

            return RedirectToAction("Index");
        }
    }
}