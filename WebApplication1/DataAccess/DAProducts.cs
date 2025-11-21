using biZTrack.Static;
using InventoryPro.Models;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using Unity.Policy;
using WebApplication1.Controllers;
using InventoryPro.Database_Layer;
using InventoryPro.Interfaces;
//using InventoryPro.Models;

namespace InventoryPro.DataAccess
{
    public class DAProducts : IProducts
    {
        private readonly string ProcedureName = "InventoryProducts";

        public Response GetAllProducts(ProductsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<ProductsModel> ProductList = new List<ProductsModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        ProductsModel Product = new ProductsModel
                        {

                            ProductID = row["ProductID"].ToString(),
                            ProductName = row["ProductName"].ToString(),
                            CategoryID = row["CategoryID"].ToString(),
                            UnitID = row["UnitID"].ToString(),
                            UnitPrice = row["UnitPrice"].ToString(),
                            ReorderLevel = row["ReorderLevel"].ToString(),
                            Status = row["Status"].ToString(),
                            ProductImagePath = row["ProductImagePath"].ToString(),


                        };
                        ProductList.Add(Product);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = ProductList;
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



        public Response GetProductsByProductId(ProductsRequestAPI requestAPI)
        {

            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<ProductsModel> ProductList = new List<ProductsModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        ProductsModel Product = new ProductsModel
                        {
                            ProductID = row["ProductID"].ToString(),
                            ProductName = row["ProductName"].ToString(),
                            CategoryID = row["CategoryID"].ToString(),
                            UnitID = row["UnitID"].ToString(),
                            UnitPrice = row["UnitPrice"].ToString(),
                            ReorderLevel = row["ReorderLevel"].ToString(),
                            Status = row["Status"].ToString(),
                            ProductImagePath = row["ProductImagePath"].ToString(),
                        };
                        ProductList.Add(Product);
                    }
                    result.StatusCode = 200;
                    result.ResultSet = ProductList;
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



        //public Response AddProductsDetails(ProductsRequestAPI requestAPI)
        //{
        //    Response result = new Response();
        //    requestAPI.ActionType = "3"; // Example ActionType for adding a category

        //    using (var dbConnect = new DBconnect())
        //    {
        //        ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

        //        if (res.ResultStatusCode == "1")
        //        {
        //            result.StatusCode = 200;
        //            result.Result = "Product added successfully!";
        //        }
        //        else
        //        {
        //            result.StatusCode = 500;
        //            result.Result = res.ExceptionMessage;
        //        }
        //    }
        //    return result;
        //}

        public Response AddProductsDetails(ProductsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3";
          
            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = res.Result;
                    result.ResultSet = new { ProductCode = res.P_PROCODE};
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


        public Response PutProductsDetails(ProductsRequestAPI requestAPI)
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