using System;
using Newtonsoft.Json;

namespace EcommerceRealtimeSystem.Models
{
    public class RawOrder
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("customerId")]
        public string CustomerId { get; set; }

        [JsonProperty("productId")]
        public string ProductId { get; set; }

        [JsonProperty("productName")]
        public string ProductName { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("unitPrice")]
        public decimal UnitPrice { get; set; }

        [JsonProperty("orderTimestamp")]
        public DateTime OrderTimestamp { get; set; } = DateTime.UtcNow;

        [JsonProperty("category")]
        public string Category { get; set; }
    }
}