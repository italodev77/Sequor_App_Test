using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SequorWinForms.Models
{
    public class Material
    {
        [JsonPropertyName("materialCode")] public string MaterialCode { get; set; } = string.Empty;
        [JsonPropertyName("materialDescription")] public string MaterialDescription { get; set; } = string.Empty;
        public override string ToString() => $"{MaterialCode} - {MaterialDescription}";
    }
}
