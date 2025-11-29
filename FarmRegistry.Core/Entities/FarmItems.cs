using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmRegistry.Core.Entities
{
    public class FarmItems
    {
        public int id { get ; set; }
        public string Item { get; set; }    
        public string Description { get; set; }
        public string Brand { get; set; }
        public string Hectare { get; set; }
        public string Unit { get; set; }
        public decimal UnitCost { get; set; }
        public decimal CostSolar { get; set; }
        public decimal CostGasoline { get; set; }
        public decimal CostSolarPanel { get; set; }
    }
}
