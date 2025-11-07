using System.Collections.Generic;
using System.Threading.Tasks;
using EcommerceRealtimeSystem.Models;

namespace EcommerceRealtimeSystem.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<ProcessedOrder>> GetOrdersAsync();
        Task<ProcessedOrder> GetOrderAsync(string id);
        Task AddOrderAsync(ProcessedOrder order);
        Task UpdateOrderAsync(string id, ProcessedOrder order);
        Task DeleteOrderAsync(string id);
        Task<DashboardViewModel> GetDashboardDataAsync();
        Task<IEnumerable<ProcessedOrder>> GetOrdersByCustomerAsync(string customerId);
        Task<int> GetTotalOrdersCountAsync();
        Task<decimal> GetTotalRevenueAsync();
    }
}