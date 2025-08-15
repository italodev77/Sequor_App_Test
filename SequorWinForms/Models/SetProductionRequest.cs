using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SequorWinForms.Models
{
    public class SetProductionRequest
    {
        public string email { get; set; }
        public string order { get; set; }
        public string productionDate { get; set; }
        public string productionTime { get; set; }
        public double quantity { get; set; }
        public string materialCode { get; set; }
        public double cycleTime { get; set; }
    }
}
