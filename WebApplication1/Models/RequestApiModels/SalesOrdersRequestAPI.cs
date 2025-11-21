using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryPro.Models.RequestApiModels
{
    public class SalesOrdersRequestAPI : RequestAPI
    {
        public string SalesOrderID { get; set; }
        public string CustomerID { get; set; }
        public string OrderDate { get; set; }
        public string OrderStatus { get; set; }
        public string Status { get; set; } // A / I
    }
}