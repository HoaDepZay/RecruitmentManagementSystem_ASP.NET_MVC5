using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Web.Helpers;
using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    public class StaffController : Controller
    {
        private readonly IStaffService _staffService;
        private readonly IPermissionService _permissionService;
        private readonly IMemoryCache _cache;

        public StaffController(IStaffService staffService, IPermissionService permissionService, IMemoryCache cache)
        {
            _staffService = staffService;
            _permissionService = permissionService;
            _cache = cache;
        }

        private bool IsRateLimited(string key, int maxPerMinute)
        {
            var count = _cache.Get<int>(key);
            if (count >= maxPerMinute) return true;
            _cache.Set(key, count + 1, TimeSpan.FromMinutes(1));
            return false;
        }

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

        [HttpGet]
        [RequirePermission("STAFF.VIEW")]
        public ActionResult Index(string tab = "staff", string search = null, int page = 1)
        {
            var staffList = _staffService.GetAllStaff(search);
            var (pagedStaff, pagination) = PaginationHelper.Paginate(staffList, page, 12, "indigo");
            var invitations = _staffService.GetAllInvitations();

            ViewBag.Tab = tab;
            ViewBag.Search = search;
            ViewBag.Pagination = pagination;
            ViewBag.Invitations = invitations;
            ViewBag.TotalStaff = staffList.Count;
            return View(pagedStaff);
        }

        [HttpGet]
        [RequirePermission("STAFF.INVITE")]
        public ActionResult Invite()
        {
            ViewBag.Groups = _permissionService.GetAllGroups();
            ViewBag.Permissions = _permissionService.GetAllPermissions();
            return View(new InviteStaffDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.INVITE")]
        public async Task<ActionResult> Invite(InviteStaffDto dto)
        {
            if (IsRateLimited($"rl_staff_invite_{CurrentUserId}", 5))
            {
                TempData["Error"] = "Bạn thao tác gửi lời mời quá nhanh (tối đa 5 lời mời/phút). Vui lòng đợi giây lát.";
                ViewBag.Groups = _permissionService.GetAllGroups();
                ViewBag.Permissions = _permissionService.GetAllPermissions();
                return View(dto);
            }

            var baseUrl = $"{Request.Url.Scheme}://{Request.Url.Authority}";
            var res = await _staffService.InviteStaffAsync(CurrentUserId, dto, baseUrl);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                ViewBag.Groups = _permissionService.GetAllGroups();
                ViewBag.Permissions = _permissionService.GetAllPermissions();
                return View(dto);
            }

            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "invitations" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.INVITE")]
        public async Task<ActionResult> ResendInvite(int id)
        {
            var cooldownKey = $"rl_staff_resend_{CurrentUserId}_{id}";
            if (_cache.TryGetValue<bool>(cooldownKey, out _))
            {
                TempData["Error"] = "Vui lòng đợi 60 giây trước khi gửi lại email cho lời mời này.";
                return RedirectToAction(nameof(Index), new { tab = "invitations" });
            }

            var baseUrl = $"{Request.Url.Scheme}://{Request.Url.Authority}";
            var res = await _staffService.ResendInvitationAsync(CurrentUserId, id, baseUrl);
            if (res.Success)
            {
                _cache.Set(cooldownKey, true, TimeSpan.FromSeconds(60));
            }
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "invitations" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.INVITE")]
        public ActionResult RevokeInvite(int id)
        {
            var res = _staffService.RevokeInvitation(CurrentUserId, id);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "invitations" });
        }

        [HttpGet]
        [RequirePermission("STAFF.VIEW")]
        public ActionResult InvitationDetail(int id)
        {
            var inv = _staffService.GetInvitationDetail(id);
            if (inv == null)
            {
                TempData["Error"] = "Không tìm thấy lời mời nhân sự.";
                return RedirectToAction(nameof(Index), new { tab = "invitations" });
            }

            if (inv.AcceptedUserId.HasValue)
            {
                return RedirectToAction(nameof(Detail), new { id = inv.AcceptedUserId.Value });
            }

            ViewBag.AllGroups = _permissionService.GetAllGroups();
            ViewBag.AllPermissions = _permissionService.GetAllPermissions();
            return View(inv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public ActionResult UpdateInvitationPermissions(int invitationId, List<int> groupIds, List<int> permissionIds, List<int> delegatablePermissionIds)
        {
            var res = _staffService.UpdateInvitationPermissions(CurrentUserId, invitationId, groupIds, permissionIds, delegatablePermissionIds);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(InvitationDetail), new { id = invitationId });
        }

        [HttpGet]
        [RequirePermission("STAFF.VIEW")]
        public ActionResult Detail(int id)
        {
            var detail = _staffService.GetStaffDetail(id);
            if (detail == null)
            {
                TempData["Error"] = "Không tìm thấy nhân viên nội bộ.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.AllGroups = _permissionService.GetAllGroups();
            ViewBag.AllPermissions = _permissionService.GetAllPermissions();
            return View(detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.INVITE")]
        public ActionResult ToggleStatus(int id)
        {
            var res = _staffService.ToggleStaffStatus(CurrentUserId, id);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public ActionResult AssignGroups(int staffUserId, List<int> groupIds)
        {
            var res = _permissionService.AssignStaffGroups(CurrentUserId, staffUserId, groupIds);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = staffUserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public ActionResult SavePermissions(int staffUserId, List<int> groupIds, List<int> permissionIds, List<int> delegatablePermissionIds)
        {
            var res = _permissionService.SaveStaffPermissions(CurrentUserId, staffUserId, groupIds, permissionIds, delegatablePermissionIds);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = staffUserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public ActionResult GrantDirectPermission(int staffUserId, int permissionId, bool canDelegate, int? durationDays)
        {
            var res = _permissionService.GrantDirectPermission(CurrentUserId, staffUserId, permissionId, canDelegate, durationDays);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = staffUserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public ActionResult ToggleDelegate(int directId, int staffUserId)
        {
            var res = _permissionService.ToggleDirectPermissionDelegate(CurrentUserId, directId);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = staffUserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public ActionResult RevokeDirect(int directId, int staffUserId)
        {
            var res = _permissionService.RevokeDirectPermission(CurrentUserId, directId);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = staffUserId });
        }
    }
}
