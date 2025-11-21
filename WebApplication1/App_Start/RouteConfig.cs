using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace InventoryPro
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Add this specific route for PhotoPreview BEFORE the default route
            routes.MapRoute(
                name: "PhotoPreview",
                url: "Products/PhotoPreview/{ProductID}",
                defaults: new
                {
                    controller = "Products",
                    action = "PhotoPreview",
                    ProductID = UrlParameter.Optional
                }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
