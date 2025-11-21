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
    public class DASuppliers : ISuppliers
    {
        private readonly string ProcedureName = "InventorySuppliers";

        public Response GetAllSuppliers(SuppliersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<SuppliersModel> SupplierList = new List<SuppliersModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        SuppliersModel Supplier = new SuppliersModel
                        {

                            SupplierID = row["SupplierID"].ToString(),
                            SupplierName = row["SupplierName"].ToString(),
                            ContactPerson = row["ContactPerson"].ToString(),
                            Phone = row["Phone"].ToString(),
                            Email = row["Email"].ToString(),
                            Address = row["Address"].ToString(),
                            Status = row["Status"].ToString(),

                        };
                        SupplierList.Add(Supplier);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = SupplierList;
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



        public Response GetSuppliersBySupplierId(SuppliersRequestAPI requestAPI)
        {

            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<SuppliersModel> SupplierList = new List<SuppliersModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        SuppliersModel Supplier = new SuppliersModel
                        {
                            SupplierID = row["SupplierID"].ToString(),
                            SupplierName = row["SupplierName"].ToString(),
                            ContactPerson = row["ContactPerson"].ToString(),
                            Phone = row["Phone"].ToString(),
                            Email = row["Email"].ToString(),
                            Address = row["Address"].ToString(),
                            Status = row["Status"].ToString(),
                        };
                        SupplierList.Add(Supplier);
                    }
                    result.StatusCode = 200;
                    result.ResultSet = SupplierList;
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



        public Response AddSuppliersDetails(SuppliersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3"; // Example ActionType for adding a category

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "Supplier added successfully!";
                }
                else
                {
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
            }
            return result;
        }



        public Response PutSuppliersDetails(SuppliersRequestAPI requestAPI)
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