using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace RMS.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            System.Web.Helpers.AntiForgeryConfig.UniqueClaimTypeIdentifier = System.Security.Claims.ClaimTypes.NameIdentifier;
            AreaRegistration.RegisterAllAreas();
            UnityConfig.RegisterComponents();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            RMS.Web.DbSeeder.Seed();
            BackgroundJobsRunner.Start();
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var ex = Server.GetLastError();
            if (ex is HttpException httpEx && httpEx.GetHttpCode() == 404)
            {
                Server.ClearError();
                Response.Clear();
                Response.StatusCode = 404;
                Response.TrySkipIisCustomErrors = true;
                var rd = new RouteData();
                rd.Values["controller"] = "Error";
                rd.Values["action"] = "NotFound";
                IController controller = new RMS.Web.Controllers.ErrorController();
                controller.Execute(new RequestContext(new HttpContextWrapper(Context), rd));
            }
        }
    }
}
