using System;
using System.Web.Helpers;
using System.Web.Mvc;

namespace RMS.Web.Security
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class ValidateJsonAntiForgeryTokenAttribute : FilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null) throw new ArgumentNullException(nameof(filterContext));
            var request = filterContext.HttpContext.Request;
            var headerToken = request.Headers["RequestVerificationToken"];
            if (!string.IsNullOrEmpty(headerToken))
            {
                var cookie = request.Cookies[AntiForgeryConfig.CookieName];
                AntiForgery.Validate(cookie != null ? cookie.Value : null, headerToken);
            }
            else
            {
                AntiForgery.Validate();
            }
        }
    }
}
