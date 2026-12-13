using System.Web;
using System.Web.Mvc;

namespace RMS.Web
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new CustomNotFoundFilter());
        }
    }

    public class CustomNotFoundFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            if (filterContext.Exception == null
                && !filterContext.HttpContext.Request.IsAjaxRequest()
                && (filterContext.Result is HttpNotFoundResult
                    || (filterContext.Result is HttpStatusCodeResult sc && sc.StatusCode == 404)))
            {
                filterContext.HttpContext.Response.StatusCode = 404;
                filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
                filterContext.Result = new ViewResult
                {
                    ViewName = "~/Views/Error/NotFound.cshtml",
                    ViewData = filterContext.Controller.ViewData,
                    TempData = filterContext.Controller.TempData
                };
            }
            base.OnActionExecuted(filterContext);
        }
    }
}
