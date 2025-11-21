using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryPro.Models;

namespace InventoryPro.Interfaces
{
    public interface IStockTransactions
    {
        Response AddStockTransactionsDetails(StockTransactionsRequestAPI requestAPI);
        Response GetAllStockTransactions(StockTransactionsRequestAPI requestAPI);
        Response GetStockTransactionsByTransactionId(StockTransactionsRequestAPI requestAPI);
        Response PutStockTransactionsDetails(StockTransactionsRequestAPI requestAPI);

        //Response DeleteStockTransactionsDetails(GetStockTransactionsModel addStockTransactions);
    }
}
