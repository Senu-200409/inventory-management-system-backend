using BCrypt.Net;
using biZTrack.Static;
using InventoryPro.BusinessLayer;
using InventoryPro.Database_Layer;
using InventoryPro.Interfaces;
using InventoryPro.Models;
using InventoryPro.Models.RequestApiModels;

//using jdk.@internal.dynalink.beans;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;


namespace InventoryPro.DataAccess
{
    public class DAUsers : IUsers


    {
        private readonly string ProcedureName = "InventoryUsers";
        private readonly InventoryPro.BusinessLayer.PasswordHasher _passwordHasher =
            new InventoryPro.BusinessLayer.PasswordHasher();
        
        
        
        public Response PutUsersDetails(UsersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1"; // Update

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                result.StatusCode = res.ResultStatusCode == "1" ? 200 : 400;
                result.Result = res.Result;
            }

            return result;
        }






        public Response Login(UsersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "2"; // ActionType for Login

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultDataTable != null && res.ResultDataTable.Rows.Count > 0)
                {
                    string dbHash = res.ResultDataTable.Rows[0]["PasswordHash"]?.ToString();
                    string userName = res.ResultDataTable.Rows[0]["UserName"]?.ToString();

                    bool isPasswordValid = PasswordHasher.VerifyPassword(requestAPI.PasswordHash, dbHash); // plain password

                    if (isPasswordValid)
                    {
                        string token = JwtTokenGenerators.GenerateToken(userName);
                        result.StatusCode = 200;
                        result.Result = token;
                    }
                    else
                    {
                        result.StatusCode = 401;
                        result.Result = "Invalid password.";
                    }
                }
                else
                {
                    result.StatusCode = 404;
                    result.Result = "Username not found.";
                }
            }

            return result; // ✅ must return
        }





        public Response Register(UsersRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3";

            // Hash password using custom PasswordHasher
            requestAPI.PasswordHash = _passwordHasher.HashPassword(requestAPI.PasswordHash);

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "Success!!";
                }
                else
                {
                    LogHandler.WriteToLog(res.ExceptionMessage,
                        System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
                return result;
            }
        }
    }
}
//        public Response Login(UsersRequestAPI requestAPI)
//        {
//            Login result = new Login();
//            requestAPI.ActionType = "2"; // Login action
//            using (var dbConnect = new DBconnect())
//            {
//                try
//                {
//                    ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
//                    if (res.ResultStatusCode == "1")
//                    {
//                        if (res.ResultDataTable.Rows.Count > 0)
//                        {
//                            DataRow row = res.ResultDataTable.Rows[0];
//                            result.StatusCode = 200;
//                            string userId = row["sud_user_id"].ToString();
//                            string userType = row["sud_user_type"].ToString();
//                            // Generate AuthKey
//                            result.AuthKey = StaticClass.EncryptStringAES(userId + "`" + userType);
//                            // Populate result object
//                            result.Result = new LoginResult
//                            {
//                                UserID = userId,
//                                UserType = userType
//                            };
//                        }
//                        else
//                        {
//                            result.StatusCode = 404;
//                            result.Result = "Invalid username or password";
//                        }
//                    }
//                    else
//                    {
//                        LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
//                        result.StatusCode = 500;
//                        result.Result = res.ExceptionMessage;
//                    }
//                }
//                catch (Exception ex)
//                {
//                    result.StatusCode = 500;
//                    result.Result = "Unhandled error";
//                    LogHandler.WriteToLog(ex.Message, System.Reflection.MethodBase.GetCurrentMethod().Name);
//                }
//                return result;
//            }
//        }

//    }
//}

