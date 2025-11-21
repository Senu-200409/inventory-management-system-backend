using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryPro.Models;

namespace InventoryPro.Interfaces
{
    public interface ISalesOrderItems
    {
        Response AddSalesOrderItemsDetails(SalesOrderItemsRequestAPI requestAPI);
        Response GetAllSalesOrderItems(SalesOrderItemsRequestAPI requestAPI);
        Response GetSalesOrderItemsByItemId(SalesOrderItemsRequestAPI requestAPI);
    }
}
