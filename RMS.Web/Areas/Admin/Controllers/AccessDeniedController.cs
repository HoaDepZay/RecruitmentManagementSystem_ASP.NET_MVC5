using System.Linq;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    public class AccessDeniedController : Controller
    {
        private readonly IPermissionService _permissionService;

        public AccessDeniedController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        [HttpGet]
        public ActionResult Index(string code = null)
        {
            var perm = string.IsNullOrWhiteSpace(code)
                ? null
                : _permissionService.GetAllPermissions().FirstOrDefault(p => p.Code == code);
            ViewBag.Code = code;
            ViewBag.Permission = perm;
            return View();
        }
    }
}
