using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryPro.Models;

namespace InventoryPro.Interfaces
{
    public interface ISalesOrders
    {
        Response AddSalesOrdersDetails(SalesOrdersRequestAPI requestAPI);
        Response GetAllSalesOrders(SalesOrdersRequestAPI requestAPI);
        Response GetSalesOrdersBySalesOrderId(SalesOrdersRequestAPI requestAPI);
        Response PutSalesOrdersDetails(SalesOrdersRequestAPI requestAPI);

        //Response DeleteSalesOrdersDetails(GetSalesOrdersModel addSalesOrders);
    }
}
