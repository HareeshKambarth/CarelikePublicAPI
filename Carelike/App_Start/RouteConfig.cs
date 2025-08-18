using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Carelike
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            //Api Stats
            routes.MapRoute(
            name: "ApiStats",
            url: "ApiStats",
            defaults: new { controller = "ApiStats", action = "ApiStats" }
            );

            //Api Stats
            routes.MapRoute(
            name: "MoreCare",
            url: "MoreCare",
            defaults: new { controller = "ReadApi", action = "ReadApi" }
            );
                        
            //Upload File
            routes.MapRoute(
            name: "Import",
            url: "Import",
            defaults: new { controller = "Upload", action = "Upload" }
            );

            //Search Login
            routes.MapRoute(
            name: "Search",
            url: "Search",
            defaults: new { cdispid = "client", controller = "SearchLogin", action = "Login" }
            );

            //Search Login
            routes.MapRoute(
            name: "Arthritis",
            url: "Arthritis",
            defaults: new { controller = "Arthritis", action = "Upload" }
            );

            //Api Stats
            routes.MapRoute(
            name: "Melissa",
            url: "Melissa",
            defaults: new { controller = "VerifyMelissa", action = "Melissa" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Login", action = "Login", id = UrlParameter.Optional }
            );
        }
    }
}
