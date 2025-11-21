using biZTrack.Static;
using InventoryPro.Interfaces;
using InventoryPro.Models;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using InventoryPro.Database_Layer;
//using InventoryPro.Models;

namespace InventoryPro.DataAccess
{
    public class DAPurchaseOrders : IPurchaseOrders
    {
        private readonly string ProcedureName = "InventoryPurchaseOrders";

        public Response GetAllPurchaseOrders(PurchaseOrdersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<PurchaseOrdersModel> PurchaseOrderList = new List<PurchaseOrdersModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        PurchaseOrdersModel PurchaseOrder = new PurchaseOrdersModel
                        {

                            PurchaseOrderID = row["PurchaseOrderID"].ToString(),
                            SupplierID = row["SupplierID"].ToString(),
                            OrderDate = row["OrderDate"].ToString(),
                            OrderStatus = row["OrderStatus"].ToString(),
                            Status = row["Status"].ToString(),
                            

                        };
                        PurchaseOrderList.Add(PurchaseOrder);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = PurchaseOrderList;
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



        public Response GetPurchaseOrdersByPurchaseOrderId(PurchaseOrdersRequestAPI requestAPI)
        {

            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<PurchaseOrdersModel> PurchaseOrderList = new List<PurchaseOrdersModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        PurchaseOrdersModel PurchaseOrder = new PurchaseOrdersModel
                        {
                            PurchaseOrderID = row["PurchaseOrderID"].ToString(),
                            SupplierID = row["SupplierID"].ToString(),
                            OrderDate = row["OrderDate"].ToString(),
                            OrderStatus = row["OrderStatus"].ToString(),
                            Status = row["Status"].ToString(),
                        };
                        PurchaseOrderList.Add(PurchaseOrder);
                    }
                    result.StatusCode = 200;
                    result.ResultSet = PurchaseOrderList;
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



        public Response AddPurchaseOrdersDetails(PurchaseOrdersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3"; // Example ActionType for adding a category

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "PurchaseOrder added successfully!";
                }
                else
                {
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
            }
            return result;
        }



        public Response PutPurchaseOrdersDetails(PurchaseOrdersRequestAPI requestAPI)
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