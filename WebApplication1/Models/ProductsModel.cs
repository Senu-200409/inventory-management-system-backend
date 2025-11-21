using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryPro.Models
{
    public class ProductsModel
    {
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public string CategoryID { get; set; }
        public string UnitID { get; set; }
        public string UnitPrice { get; set; }
        public string ReorderLevel { get; set; }
        public string Status { get; set; } // A / I
        public string ProductImagePath { get; set; }
        public string IMAGEURL { get; internal set; }
    }
}