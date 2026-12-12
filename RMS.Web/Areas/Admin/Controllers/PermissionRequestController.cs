using System;
using System.Collections.Generic;
using System.Linq;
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
    public class PermissionRequestController : Controller
    {
        private readonly IPermissionService _permissionService;
        private readonly IMemoryCache _cache;

        public PermissionRequestController(IPermissionService permissionService, IMemoryCache cache)
        {
            _permissionService = permissionService;
            _cache = cache;
        }

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

        [HttpGet]
        public ActionResult Index(string tab = null)
        {
            bool canManage = _permissionService.HasPermission(CurrentUserId, "STAFF.PERMISSION_MANAGE");
            if (string.IsNullOrEmpty(tab))
            {
                tab = canManage ? "pending" : "my";
            }

            var myBatches = _permissionService.GetPermissionRequestBatches(CurrentUserId);
            var allBatches = canManage ? _permissionService.GetPermissionRequestBatches(null) : new List<PermissionRequestBatchDto>();

            ViewBag.CanManage = canManage;
            ViewBag.Tab = tab;
            ViewBag.MyBatches = myBatches;
            ViewBag.AllBatches = allBatches;
            ViewBag.PendingCount = allBatches.Count(b => b.OverallStatus == "PENDING");
            return View();
        }

        [HttpGet]
        public ActionResult Create()
        {
            var allPerms = _permissionService.GetAllPermissions();
            var effective = _permissionService.GetEffectivePermissions(CurrentUserId);

            var lockedPermIds = allPerms
                .Where(p => effective.IsSuperAdmin || effective.AllowedCodes.Contains(p.Code))
                .Select(p => p.Id)
                .ToHashSet();

            var lockedDelegateIds = allPerms
                .Where(p => effective.IsSuperAdmin || effective.DelegatableCodes.Contains(p.Code))
                .Select(p => p.Id)
                .ToHashSet();

            ViewBag.AllPermissions = allPerms;
            ViewBag.LockedPermissionIds = lockedPermIds;
            ViewBag.LockedDelegateIds = lockedDelegateIds;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Submit(List<int> permissionIds, List<int> delegatablePermissionIds, string reason, int? requestedDays)
        {
            var rlKey = $"rl_perm_req_{CurrentUserId}";
            int recentCount = _cache.Get<int>(rlKey);
            if (recentCount >= 5)
            {
                TempData["Error"] = "Bạn gửi yêu cầu quá nhanh (tối đa 5 phiếu/phút). Vui lòng đợi giây lát.";
                return RedirectToAction(nameof(Create));
            }

            var res = _permissionService.SubmitPermissionRequestBatch(CurrentUserId, permissionIds, delegatablePermissionIds, reason, requestedDays);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            if (!res.Success)
            {
                return RedirectToAction(nameof(Create));
            }

            _cache.Set(rlKey, recentCount + 1, TimeSpan.FromMinutes(1));
            return RedirectToAction(nameof(Index), new { tab = "my" });
        }

        [HttpGet]
        public ActionResult Detail(int id)
        {
            bool canManage = _permissionService.HasPermission(CurrentUserId, "STAFF.PERMISSION_MANAGE");
            var batch = _permissionService.GetPermissionRequestBatchDetail(id);
            if (batch == null)
            {
                TempData["Error"] = "Không tìm thấy phiếu yêu cầu cấp quyền.";
                return RedirectToAction(nameof(Index));
            }

            if (!canManage && batch.RequesterUserId != CurrentUserId)
            {
                return RedirectToAction("Index", "AccessDenied", new { area = "Admin", code = "STAFF.PERMISSION_MANAGE" });
            }

            ViewBag.CanManage = canManage;
            return View(batch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public ActionResult ReviewBatch(int anchorRequestId, List<int> approvedItemIds, List<int> grantDelegateItemIds, int? grantDays, string reviewNote, bool rejectAll = false)
        {
            var approved = rejectAll ? new List<int>() : (approvedItemIds ?? new List<int>());
            var res = _permissionService.ReviewPermissionRequestBatch(CurrentUserId, anchorRequestId, approved, grantDelegateItemIds, grantDays, reviewNote);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = anchorRequestId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public ActionResult Review(int requestId, bool approve, bool grantCanDelegate, int? grantDays, string reviewNote)
        {
            var res = _permissionService.ReviewPermissionRequest(CurrentUserId, requestId, approve, grantCanDelegate, grantDays, reviewNote);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "pending" });
        }
    }
}
