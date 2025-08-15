using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SequorWinForms.Models
{
    public class SetProductionRequest
    {
        [JsonPropertyName("email")] public string Email { get; set; } = string.Empty;
        [JsonPropertyName("order")] public string Order { get; set; } = string.Empty;
        [JsonPropertyName("productionDate")] public string ProductionDate { get; set; } = string.Empty;
        [JsonPropertyName("productionTime")] public string ProductionTime { get; set; } = string.Empty;
        [JsonPropertyName("quantity")] public double Quantity { get; set; }
        [JsonPropertyName("materialCode")] public string MaterialCode { get; set; } = string.Empty;
        [JsonPropertyName("cycleTime")] public double CycleTime { get; set; }
    }
}
