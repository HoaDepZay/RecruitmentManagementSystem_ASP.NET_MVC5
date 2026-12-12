using System.Security.Claims;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("STAFF.PERMISSION_MANAGE")]
    public class PermissionGroupController : Controller
    {
        private readonly IPermissionService _permissionService;

        public PermissionGroupController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

        [HttpGet]
        public ActionResult Index()
        {
            var groups = _permissionService.GetAllGroups();
            return View(groups);
        }

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.AllPermissions = _permissionService.GetAllPermissions();
            return View("Detail", new PermissionGroupDto { IsActive = true });
        }

        [HttpGet]
        public ActionResult Detail(int id)
        {
            var group = _permissionService.GetGroupDetail(id);
            if (group == null)
            {
                TempData["Error"] = "Không tìm thấy nhóm quyền.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.AllPermissions = _permissionService.GetAllPermissions();
            return View(group);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(SavePermissionGroupDto dto)
        {
            var res = _permissionService.SaveGroup(CurrentUserId, dto);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                return dto.Id > 0 ? RedirectToAction(nameof(Detail), new { id = dto.Id }) : RedirectToAction(nameof(Create));
            }
            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = res.GroupId });
        }
    }
}
