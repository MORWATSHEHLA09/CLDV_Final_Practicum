using System;
using Newtonsoft.Json;

namespace EcommerceRealtimeSystem.Models
{
    public class ProcessedOrder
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

        [JsonProperty("totalAmount")]
        public decimal TotalAmount { get; set; }

        [JsonProperty("orderTimestamp")]
        public DateTime OrderTimestamp { get; set; }

        [JsonProperty("processedTimestamp")]
        public DateTime ProcessedTimestamp { get; set; } = DateTime.UtcNow;

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("isHighValue")]
        public bool IsHighValue { get; set; }

        [JsonProperty("discountApplied")]
        public decimal DiscountApplied { get; set; }

        [JsonProperty("finalAmount")]
        public decimal FinalAmount { get; set; }

        [JsonProperty("processingTimeMs")]
        public double ProcessingTimeMs { get; set; }
    }
}