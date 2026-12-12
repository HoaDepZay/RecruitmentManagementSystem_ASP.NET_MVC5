using System.Security.Claims;
using System.Security.Principal;

namespace RMS.Web.Helpers
{
    public static class PrincipalExtensions
    {
        public static Claim FindFirst(this IPrincipal principal, string claimType)
        {
            return (principal as ClaimsPrincipal)?.FindFirst(claimType);
        }

        public static string FindFirstValue(this IPrincipal principal, string claimType)
        {
            return (principal as ClaimsPrincipal)?.FindFirst(claimType)?.Value;
        }
    }
}
