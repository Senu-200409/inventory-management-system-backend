
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Unity;
using InventoryPro.DataAccess;
using InventoryPro.Interfaces;


namespace InventoryPro
//{
//    public class MvcApplication : System.Web.HttpApplication
//    {
//        protected void Application_Start()
//        {
//            //GlobalConfiguration.Configure(WebApiConfig.Register);
//            AreaRegistration.RegisterAllAreas();
//            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
//            RouteConfig.RegisterRoutes(RouteTable.Routes);
//            BundleConfig.RegisterBundles(BundleTable.Bundles);

//            AreaRegistration.RegisterAllAreas();
//            UnityContainer container = new UnityContainer();
//            UnityConfig.RegisterComponents();

//            //container.RegisterType<ITest, DATest>();
//        }
//    }
//}

//using InventoryPro;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.Http;
//using System.Web.Mvc;
//using System.Web.Optimization;
//using System.Web.Routing;
//using Unity;
//using WebApplication1.DataAccess;
//using WebApplication1.Interfaces;
//namespace WebApplication1
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            //GlobalConfiguration.Configure(WebApiConfig.Register);
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            UnityContainer container = new UnityContainer();
            UnityConfig.RegisterComponents();
            //container.RegisterType<ITest, DATest>();
        }
        // :small_blue_diamond: Add this method for CORS
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
           HttpContext.Current.Response.AddHeader("Access-Control-Allow-Origin", "http://localhost:5173");
            //HttpContext.Current.Response.AddHeader("Access-Control-Allow-Origin", "https://dsinventory.dockyardsoftware.com");
            HttpContext.Current.Response.AddHeader("Access-Control-Allow-Headers", "Content-Type, Authorization");
            HttpContext.Current.Response.AddHeader("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
            // Handle preflight requests
            if (HttpContext.Current.Request.HttpMethod == "OPTIONS")
            {
                HttpContext.Current.Response.End();
            }
        }
    }
}