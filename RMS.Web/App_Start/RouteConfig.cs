using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace RMS.Web
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapMvcAttributeRoutes();

            routes.MapRoute(
                name: "MediaProxy",
                url: "media/{*objectName}",
                defaults: new { controller = "Media", action = "Get" },
                namespaces: new[] { "RMS.Web.Controllers" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "RMS.Web.Controllers" }
            );

            routes.MapRoute(
                name: "NotFoundCatchAll",
                url: "{*url}",
                defaults: new { controller = "Error", action = "NotFound" },
                namespaces: new[] { "RMS.Web.Controllers" }
            );
        }
    }
}
