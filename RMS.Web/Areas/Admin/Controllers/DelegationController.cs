using System;
using System.Linq;
using System.Security.Claims;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    public class DelegationController : Controller
    {
        private readonly IPermissionService _permissionService;
        private readonly IStaffService _staffService;
        private readonly IMemoryCache _cache;

        public DelegationController(IPermissionService permissionService, IStaffService staffService, IMemoryCache cache)
        {
            _permissionService = permissionService;
            _staffService = staffService;
            _cache = cache;
        }

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

        [HttpGet]
        public ActionResult Index()
        {
            var effective = _permissionService.GetEffectivePermissions(CurrentUserId);
            var delegatablePerms = effective.Details.Where(d => d.CanDelegate).ToList();
            var colleagues = _staffService.GetAllStaff()
                .Where(s => s.UserId != CurrentUserId && s.Status == "ACTIVE" && !s.IsSuperAdmin)
                .ToList();
            var myDelegations = _permissionService.GetMyDelegations(CurrentUserId);

            ViewBag.DelegatablePerms = delegatablePerms;
            ViewBag.Colleagues = colleagues;
            ViewBag.MyDelegations = myDelegations;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delegate(int targetStaffUserId, int permissionId, int? durationDays)
        {
            var rlKey = $"rl_delegate_{CurrentUserId}";
            int recentCount = _cache.Get<int>(rlKey);
            if (recentCount >= 10)
            {
                TempData["Error"] = "Bạn thao tác ủy quyền quá nhanh (tối đa 10 lượt/phút). Vui lòng đợi giây lát.";
                return RedirectToAction(nameof(Index));
            }

            var res = _permissionService.DelegatePermission(CurrentUserId, targetStaffUserId, permissionId, durationDays);
            if (res.Success)
            {
                _cache.Set(rlKey, recentCount + 1, TimeSpan.FromMinutes(1));
            }
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Revoke(int id)
        {
            var res = _permissionService.RevokeDelegation(CurrentUserId, id);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
