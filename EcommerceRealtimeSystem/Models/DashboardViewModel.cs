using System;
using System.Collections.Generic;

namespace EcommerceRealtimeSystem.Models
{
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int HighValueOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public List<ProcessedOrder> RecentOrders { get; set; } = new List<ProcessedOrder>();
        public Dictionary<string, int> OrdersByCategory { get; set; } = new Dictionary<string, int>();
    }
}