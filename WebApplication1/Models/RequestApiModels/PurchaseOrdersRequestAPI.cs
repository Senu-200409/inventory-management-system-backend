using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryPro.Models.RequestApiModels
{
    public class PurchaseOrdersRequestAPI : RequestAPI
    {
        public string PurchaseOrderID { get; set; }
        public string SupplierID { get; set; }
        public string OrderDate { get; set; }
        public string OrderStatus { get; set; }
        public string Status { get; set; } // A / I
    }
}