using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SequorWinForms.Services
{
    public class Order
    {
        public string order { get; set; }
        public double quantity { get; set; }
        public string productCode { get; set; }
        public string productDescription { get; set; }
        public string image { get; set; }
        public double cycleTime { get; set; }
        public List<Material> materials { get; set; }
    }
}
