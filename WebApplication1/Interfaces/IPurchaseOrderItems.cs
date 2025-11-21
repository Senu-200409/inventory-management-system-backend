using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryPro.Models;

namespace InventoryPro.Interfaces
{
    public interface IPurchaseOrderItems
    {
        Response AddPurchaseOrderItemsDetails(PurchaseOrderItemsRequestAPI requestAPI);
        Response GetAllPurchaseOrderItems(PurchaseOrderItemsRequestAPI requestAPI);
        Response GetPurchaseOrderItemsByItemId(PurchaseOrderItemsRequestAPI requestAPI);
    }
}
