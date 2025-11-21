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
//using InventoryPro.Models;

namespace InventoryPro.DataAccess
{
    public class DAPurchaseOrderItems : IPurchaseOrderItems
    {
        private readonly string ProcedureName = "InventoryPurchaseOrderItems";

        public Response GetAllPurchaseOrderItems(PurchaseOrderItemsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<PurchaseOrderItemsModel> PurchaseOrderItemList = new List<PurchaseOrderItemsModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        PurchaseOrderItemsModel PurchaseOrderItem = new PurchaseOrderItemsModel
                        {

                            ItemID = row["ItemID"].ToString(),
                            PurchaseOrderID = row["PurchaseOrderID"].ToString(),
                            ProductID = row["ProductID"].ToString(),
                            Quantity = row["Quantity"].ToString(),
                            UnitPrice = row["UnitPrice"].ToString(),
                            Status = row["Status"].ToString(),


                        };
                        PurchaseOrderItemList.Add(PurchaseOrderItem);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = PurchaseOrderItemList;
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



        public Response GetPurchaseOrderItemsByItemId(PurchaseOrderItemsRequestAPI requestAPI)
        {

            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<PurchaseOrderItemsModel> PurchaseOrderItemList = new List<PurchaseOrderItemsModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        PurchaseOrderItemsModel PurchaseOrderItem = new PurchaseOrderItemsModel
                        {
                            ItemID = row["ItemID"].ToString(),
                            PurchaseOrderID = row["PurchaseOrderID"].ToString(),
                            ProductID = row["ProductID"].ToString(),
                            Quantity = row["Quantity"].ToString(),
                            UnitPrice = row["UnitPrice"].ToString(),
                            Status = row["Status"].ToString(),
                        };
                        PurchaseOrderItemList.Add(PurchaseOrderItem);
                    }
                    result.StatusCode = 200;
                    result.ResultSet = PurchaseOrderItemList;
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



        //public Response AddPurchaseOrderItemsDetails(PurchaseOrderItemsRequestAPI requestAPI)
        //{
        //    Response result = new Response();
        //    requestAPI.ActionType = "3"; // Example ActionType for adding a category

        //    using (var dbConnect = new DBconnect())
        //    {
        //        ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

        //        if (res.ResultStatusCode == "1")
        //        {
        //            result.StatusCode = 200;
        //            result.Result = "PurchaseOrderItem added successfully!";
        //        }
        //        else
        //        {
        //            result.StatusCode = 500;
        //            result.Result = res.ExceptionMessage;
        //        }
        //    }
        //    return result;
        //}
        public Response AddPurchaseOrderItemsDetails(PurchaseOrderItemsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3";

            using (var dbConnect = new DBconnect())
            {
                // Use ProcedureWrite instead of ProcedureRead for INSERT operations
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "PurchaseOrderItem added successfully!";
                }
                else
                {
                    LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
            }
            return result;
        }



        //public Response PutPurchaseOrdersDetails(PurchaseOrderItemsRequestAPI requestAPI)
        //{
        //    Response result = new Response();
        //    requestAPI.ActionType = "4"; // Update

        //    using (var dbConnect = new DBconnect())
        //    {
        //        ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

        //        result.StatusCode = res.ResultStatusCode == "1" ? 200 : 400;
        //        result.Result = res.Result;
        //    }

        //    return result;
        //}
    }
}