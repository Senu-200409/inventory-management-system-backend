using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryPro.Models
{
    public class PurchaseOrderItemsModel
    {
        public string ItemID { get; set; }
        public string PurchaseOrderID { get; set; }
        public string ProductID { get; set; }
        public string Quantity { get; set; }
        public string UnitPrice { get; set; }
        public string Status { get; set; } // A / I
    }
}