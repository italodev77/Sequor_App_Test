using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SequorWinForms.Models
{
    public class GetOrdersResponse
    {
        [JsonPropertyName("orders")] public List<Order> Orders { get; set; } = new();
    }
}
