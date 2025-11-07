using System.Collections.Generic;
using System.Threading.Tasks;
using EcommerceRealtimeSystem.Models;

namespace EcommerceRealtimeSystem.Services
{
    public interface ICosmosDbService
    {
        Task<IEnumerable<ProcessedOrder>> GetOrdersAsync(string queryString);
        Task<ProcessedOrder> GetOrderAsync(string id);
        Task AddOrderAsync(ProcessedOrder order);
        Task UpdateOrderAsync(string id, ProcessedOrder order);
        Task DeleteOrderAsync(string id);
        Task<DashboardViewModel> GetDashboardDataAsync();
        Task<IEnumerable<ProcessedOrder>> GetOrdersByCustomerAsync(string customerId);
    }
}