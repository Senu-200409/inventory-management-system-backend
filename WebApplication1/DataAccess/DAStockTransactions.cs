using biZTrack.Static;
using InventoryPro.Interfaces;
using InventoryPro.Models;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using InventoryPro.Database_Layer;


namespace InventoryPro.DataAccess
{
    public class DAStockTransactions : IStockTransactions
    {
        private readonly string ProcedureName = "InventoryStockTransactions";

        public Response GetAllStockTransactions(StockTransactionsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<StockTransactionsModel> StockTransactionList = new List<StockTransactionsModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        StockTransactionsModel StockTransaction = new StockTransactionsModel
                        {

                            TransactionID = row["TransactionID"].ToString(),
                            ProductID = row["ProductID"].ToString(),
                            UserID = row["UserID"].ToString(),
                            Quantity = row["Quantity"].ToString(),
                            TransactionType = row["TransactionType"].ToString(),
                            TransactionDate = row["TransactionDate"].ToString(),
                            ReferenceNo = row["ReferenceNo"].ToString(),
                            Status = row["Status"].ToString(),
                            OrderItemID = row["OrderItemID"].ToString(),
                            OrderItemType = row["OrderItemType"].ToString(),
                            BalanceQuantity = row["BalanceQuantity"].ToString(),

                        };
                        StockTransactionList.Add(StockTransaction);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = StockTransactionList;
                }
                else
                {
                    LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }

                return result;
            }
        }



        public Response GetStockTransactionsByTransactionId(StockTransactionsRequestAPI requestAPI)
        {

            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<StockTransactionsModel> StockTransactionList = new List<StockTransactionsModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        StockTransactionsModel StockTransaction = new StockTransactionsModel
                        {
                            TransactionID = row["TransactionID"].ToString(),
                            ProductID = row["ProductID"].ToString(),
                            UserID = row["UserID"].ToString(),
                            Quantity = row["Quantity"].ToString(),
                            TransactionType = row["TransactionType"].ToString(),
                            TransactionDate = row["TransactionDate"].ToString(),
                            ReferenceNo = row["ReferenceNo"].ToString(),
                            Status = row["Status"].ToString(),
                            OrderItemID = row["OrderItemID"].ToString(),
                            OrderItemType = row["OrderItemType"].ToString(),
                            BalanceQuantity = row["BalanceQuantity"].ToString(),
                        };
                        StockTransactionList.Add(StockTransaction);
                    }
                    result.StatusCode = 200;
                    result.ResultSet = StockTransactionList;
                }
                else
                {
                    LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
                return result;
            }
        }



        public Response AddStockTransactionsDetails(StockTransactionsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3"; // Example ActionType for adding a category

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "StockTransaction added successfully!";
                }
                else
                {
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
            }
            return result;
        }



        public Response PutStockTransactionsDetails(StockTransactionsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "4"; // Update

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                result.StatusCode = res.ResultStatusCode == "1" ? 200 : 400;
                result.Result = res.Result;
            }

            return result;
        }
    }
}