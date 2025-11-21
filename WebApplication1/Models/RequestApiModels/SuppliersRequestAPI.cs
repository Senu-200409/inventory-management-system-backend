using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryPro.Models.RequestApiModels
{
    public class SuppliersRequestAPI : RequestAPI
    {
        public string SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Status { get; set; } // A / I
    }
}