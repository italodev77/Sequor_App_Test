using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SequorWinForms.Models
{
    public class Order
    {
        [JsonPropertyName("order")] public string OrderNumber { get; set; } = string.Empty;
        [JsonPropertyName("quantity")] public double Quantity { get; set; }
        [JsonPropertyName("productCode")] public string ProductCode { get; set; } = string.Empty;
        [JsonPropertyName("productDescription")] public string ProductDescription { get; set; } = string.Empty;
        [JsonPropertyName("image")] public string? Image { get; set; }
        [JsonPropertyName("cycleTime")] public double CycleTime { get; set; }
        [JsonPropertyName("materials")] public List<Material> Materials { get; set; } = new();
        public override string ToString() => $"{OrderNumber} - {ProductDescription}";
    }
}
