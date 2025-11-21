using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryPro.Models.RequestApiModels
{
    public class StockTransactionsRequestAPI : RequestAPI
    {
        public string TransactionID { get; set; }
        public string ProductID { get; set; }
        public string UserID { get; set; }
        public string Quantity { get; set; }
        public string TransactionType { get; set; }
        public string TransactionDate { get; set; }
        public string ReferenceNo { get; set; }
        public string Status { get; set; } // A / I
        public string OrderItemID { get; set; }
        public string OrderItemType { get; set; }    // "PO" / "SO"
        public string BalanceQuantity { get; set; }
    }
}