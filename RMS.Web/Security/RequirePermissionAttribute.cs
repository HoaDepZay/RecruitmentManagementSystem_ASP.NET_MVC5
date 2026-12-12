using System;
using System.Security.Claims;
using System.Web.Mvc;
using RMS.BLL.Services;

namespace RMS.Web.Security
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequirePermissionAttribute : AuthorizeAttribute
    {
        private readonly string _permissionCode;

        public RequirePermissionAttribute(string permissionCode)
        {
            _permissionCode = permissionCode;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var user = filterContext.HttpContext.User;
            if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
            {
                filterContext.Result = new RedirectResult("/Auth/Login");
                return;
            }

            if (!user.IsInRole("ADMIN") && !user.IsInRole("Admin"))
            {
                filterContext.Result = new HttpStatusCodeResult(403);
                return;
            }

            var claimsPrincipal = user as ClaimsPrincipal;
            var uidStr = claimsPrincipal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(uidStr, out int userId))
            {
                filterContext.Result = new RedirectResult("/Auth/Login");
                return;
            }

            var permService = DependencyResolver.Current.GetService<IPermissionService>();
            if (permService == null || !permService.HasPermission(userId, _permissionCode))
            {
                bool isAjax = string.Equals(filterContext.HttpContext.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
                if (isAjax)
                {
                    filterContext.HttpContext.Response.StatusCode = 403;
                    filterContext.Result = new JsonResult
                    {
                        Data = new { success = false, message = $"Bạn không có quyền '{_permissionCode}' để thực hiện thao tác này." },
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                }
                else
                {
                    filterContext.Result = new RedirectResult($"/Admin/AccessDenied?code={Uri.EscapeDataString(_permissionCode ?? "")}");
                }
            }
        }
    }
}
