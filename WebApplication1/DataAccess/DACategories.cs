using biZTrack.Static;
using InventoryPro.Models;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using InventoryPro.Database_Layer;
using InventoryPro.Interfaces;

namespace InventoryPro.DataAccess
{
    public class DACategories : ICategories
    {
        private readonly string ProcedureName = "InventoryCategories";

        public Response GetAllCategories(CategoriesRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<CategoriesModel> CategoryList = new List<CategoriesModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        CategoriesModel Category = new CategoriesModel
                        {

                            CategoryID = row["CategoryID"].ToString(),
                            CategoryName = row["CategoryName"].ToString(),
                            Status = row["Status"].ToString(),


                        };
                        CategoryList.Add(Category);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = CategoryList;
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



        public Response GetCategoriesByCategoryId(CategoriesRequestAPI requestAPI)
        {

            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<CategoriesModel> CategoryList = new List<CategoriesModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        CategoriesModel Category = new CategoriesModel
                        {
                            CategoryID = row["CategoryID"].ToString(),
                            CategoryName = row["CategoryName"].ToString(),
                            Status = row["Status"].ToString(),
                        };
                        CategoryList.Add(Category);
                    }
                    result.StatusCode = 200;
                    result.ResultSet = CategoryList;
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



        public Response AddCategoriesDetails(CategoriesRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3"; // Example ActionType for adding a category

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "Category added successfully!";
                }
                else
                {
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
            }
            return result;
        }



        public Response PutCategoriesDetails(CategoriesRequestAPI requestAPI)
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
        








            