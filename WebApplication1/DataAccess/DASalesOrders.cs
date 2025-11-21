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
    public class DASalesOrders : ISalesOrders
    {
        private readonly string ProcedureName = "InventorySalesOrders";

        public Response GetAllSalesOrders(SalesOrdersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<SalesOrdersModel> SalesOrderList = new List<SalesOrdersModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        SalesOrdersModel SalesOrder = new SalesOrdersModel
                        {

                            SalesOrderID = row["SalesOrderID"].ToString(),
                            CustomerID = row["CustomerID"].ToString(),
                            OrderDate = row["OrderDate"].ToString(),
                            OrderStatus = row["OrderStatus"].ToString(),
                            Status = row["Status"].ToString(),


                        };
                        SalesOrderList.Add(SalesOrder);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = SalesOrderList;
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



        public Response GetSalesOrdersBySalesOrderId(SalesOrdersRequestAPI requestAPI)
        {

            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<SalesOrdersModel> SalesOrderList = new List<SalesOrdersModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        SalesOrdersModel SalesOrder = new SalesOrdersModel
                        {
                            SalesOrderID = row["SalesOrderID"].ToString(),
                            CustomerID = row["CustomerID"].ToString(),
                            OrderDate = row["OrderDate"].ToString(),
                            OrderStatus = row["OrderStatus"].ToString(),
                            Status = row["Status"].ToString(),
                        };
                        SalesOrderList.Add(SalesOrder);
                    }
                    result.StatusCode = 200;
                    result.ResultSet = SalesOrderList;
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



        public Response AddSalesOrdersDetails(SalesOrdersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3"; // Example ActionType for adding a category

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "SalesOrder added successfully!";
                }
                else
                {
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
            }
            return result;
        }



        public Response PutSalesOrdersDetails(SalesOrdersRequestAPI requestAPI)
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