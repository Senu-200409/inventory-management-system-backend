//using jdk.@internal.dynalink.beans;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net;
//using System.Web;
//using System.Web.Mvc;
//using static sun.text.normalizer.ICUBinary;

//namespace InventoryPro.BusinessLayer
//{
//    public class Authentication
//    {

//        private Authenticate IAuthenticate = null;
//        //public string UserType { get; set; }
//        public string[] UserTypes { get; set; }
//        public override void OnActionExecuting(ActionExecutingContext filterContext)
//        {
//            //string userType = UserType;
//            ////Log("OnActionExecuting", filterContext.RouteData);
//            //Authenticate(filterContext, userType);
//            Authenticate(filterContext, UserTypes);
//        }
//        public void OnException(ExceptionContext filterContext)
//        {
//            string message = filterContext.RouteData.Values["controller"].ToString() + " -> " +
//               filterContext.RouteData.Values["action"].ToString() + " -> " +
//               filterContext.Exception.Message + " \t- " + DateTime.Now.ToString() + "\n";
//        }
//        public bool Authenticate(ActionExecutingContext filterContext, string[] allowedUserTypes)
//        {
//            var headers = filterContext.HttpContext.Request.Headers;
//            string[] keys = headers.AllKeys;
//            string actionName = filterContext.ActionDescriptor.ActionName;
//            if (filterContext.HttpContext.Request.RequestType != "OPTIONS")
//            {
//                if (actionName != "ValidateToken")
//                {
//                    if (keys.Contains("auth-key"))
//                    {
//                        IAuthenticate = new DAAuthenticate();
//                        string decrypted = StaticClass.DecryptStringAES(headers.GetValues("auth-key").First());
//                        string[] decryptKeys = decrypted.Split('`');
//                        string userId = decryptKeys[0];
//                        string userType = decryptKeys[1];
//                        if (IAuthenticate.Authenticate(decrypted, userType) &&
//                            allowedUserTypes.Contains(userType))
//                        {
//                            //filterContext.HttpContext.Items["UserId"] = decryptKeys[0];
//                            //filterContext.HttpContext.Items["UserType"] = decryptKeys[1];
//                            filterContext.HttpContext.Items["UserId"] = userId;
//                            filterContext.HttpContext.Items["UserType"] = userType;
//                            return true;
//                        }
//                        else
//                        {
//                            filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
//                            return false;
//                        }
//                    }
//                    else
//                    {
//                        filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
//                        return false;
//                    }
//                }
//                else
//                {
//                    return true;
//                }
//            }
//            else
//            {
//                JsonResult Res = new JsonResult
//                {
//                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
//                };
//                filterContext.Result = Res;
//                return false;
//            }
//        }

//    }
//}