using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SequorWinForms.Models
{
    public class ProductionRecord
    {
        [JsonPropertyName("order")] public string Order { get; set; } = string.Empty;
        [JsonPropertyName("date")] public string Date { get; set; } = string.Empty;
        [JsonPropertyName("quantity")] public double Quantity { get; set; }
        [JsonPropertyName("materialCode")] public string MaterialCode { get; set; } = string.Empty;
        [JsonPropertyName("cycleTime")] public double CycleTime { get; set; }
    }

    public class GetProductionResponse
    {
        [JsonPropertyName("productions")] public List<ProductionRecord> Productions { get; set; } = new();
    }   
}
