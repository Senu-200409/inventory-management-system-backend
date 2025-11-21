using biZTrack.Static;
using InventoryPro.Models;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using InventoryPro.Database_Layer;
using InventoryPro.Interfaces;

namespace InventoryPro.DataAccess
{
    public class DACustomers : ICustomers
    {
        private readonly string ProcedureName = "InventoryCustomers";

        public Response GetAllCustomers(CustomersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<CustomersModel> CustomerList = new List<CustomersModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        CustomersModel Customer = new CustomersModel
                        {

                            CustomerID = row["CustomerID"].ToString(),
                            CustomerName = row["CustomerName"].ToString(),
                            Phone = row["Phone"].ToString(),
                            Email = row["Email"].ToString(),
                            Address = row["Address"].ToString(),
                            Status = row["Status"].ToString(),
                           
                        };
                        CustomerList.Add(Customer);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = CustomerList;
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



        public Response GetCustomersByCustomerId(CustomersRequestAPI requestAPI)
        {

            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<CustomersModel> CustomerList = new List<CustomersModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        CustomersModel Customer = new CustomersModel
                        {
                            CustomerID = row["CustomerID"].ToString(),
                            CustomerName = row["CustomerName"].ToString(),
                            Phone = row["Phone"].ToString(),
                            Email = row["Email"].ToString(),
                            Address = row["Address"].ToString(),
                            Status = row["Status"].ToString(),
                        };
                        CustomerList.Add(Customer);
                    }
                    result.StatusCode = 200;
                    result.ResultSet = CustomerList;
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



        public Response AddCustomersDetails(CustomersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3"; // Example ActionType for adding a category

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "Customer added successfully!";
                }
                else
                {
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
            }
            return result;
        }



        public Response PutCustomersDetails(CustomersRequestAPI requestAPI)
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