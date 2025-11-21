using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryPro.Models.RequestApiModels
{
    public class UnitsRequestAPI : RequestAPI
    {
        public string UnitID { get; set; }
        public string UnitName { get; set; }
        public string Status { get; set; } // A / I
    }
}