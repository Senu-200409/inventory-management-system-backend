using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryPro.Models.RequestApiModels
{
    public class CategoriesRequestAPI : RequestAPI
    {
        public string CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Status { get; set; } // A / I
    }
}