using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryPro.Models;

namespace InventoryPro.Interfaces
{
    public interface IPurchaseOrders
    {
        Response AddPurchaseOrdersDetails(PurchaseOrdersRequestAPI requestAPI);
        Response GetAllPurchaseOrders(PurchaseOrdersRequestAPI requestAPI);
        Response GetPurchaseOrdersByPurchaseOrderId(PurchaseOrdersRequestAPI requestAPI);
        Response PutPurchaseOrdersDetails(PurchaseOrdersRequestAPI requestAPI);

        //Response DeletePurchaseOrdersDetails(GetPurchaseOrdersModel addPurchaseOrders);
    }
}
