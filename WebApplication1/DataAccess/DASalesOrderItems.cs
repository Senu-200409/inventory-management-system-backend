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
    public class DASalesOrderItems : ISalesOrderItems
    {
        private readonly string ProcedureName = "InventorySalesOrderItems";

        public Response GetAllSalesOrderItems(SalesOrderItemsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<SalesOrderItemsModel> SalesOrderItemList = new List<SalesOrderItemsModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        SalesOrderItemsModel SalesOrderItem = new SalesOrderItemsModel
                        {

                            ItemID = row["ItemID"].ToString(),
                            SalesOrderID = row["SalesOrderID"].ToString(),
                            ProductID = row["ProductID"].ToString(),
                            Quantity = row["Quantity"].ToString(),
                            UnitPrice = row["UnitPrice"].ToString(),
                            Status = row["Status"].ToString(),


                        };
                        SalesOrderItemList.Add(SalesOrderItem);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = SalesOrderItemList;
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



        public Response GetSalesOrderItemsByItemId(SalesOrderItemsRequestAPI requestAPI)
        {

            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<SalesOrderItemsModel> SalesOrderItemList = new List<SalesOrderItemsModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        SalesOrderItemsModel SalesOrderItem = new SalesOrderItemsModel
                        {
                            ItemID = row["ItemID"].ToString(),
                            SalesOrderID = row["SalesOrderID"].ToString(),
                            ProductID = row["ProductID"].ToString(),
                            Quantity = row["Quantity"].ToString(),
                            UnitPrice = row["UnitPrice"].ToString(),
                            Status = row["Status"].ToString(),
                        };
                        SalesOrderItemList.Add(SalesOrderItem);
                    }
                    result.StatusCode = 200;
                    result.ResultSet = SalesOrderItemList;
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



        public Response AddSalesOrderItemsDetails(SalesOrderItemsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3"; // Example ActionType for adding a category

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "SalesOrderItem added successfully!";
                }
                else
                {
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
            }
            return result;
        }



        //public Response PutSalesOrderItemsDetails(SalesOrderItemsRequestAPI requestAPI)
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