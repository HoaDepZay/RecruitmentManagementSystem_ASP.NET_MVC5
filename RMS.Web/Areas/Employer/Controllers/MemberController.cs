using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Employer.Controllers
{
        [Authorize(Roles = "EMPLOYER,Employer")]
    public class MemberController : Controller
    {
        private readonly ICompanyMemberService _memberService;
        private readonly IUnitOfWork _unitOfWork;

        public MemberController(ICompanyMemberService memberService, IUnitOfWork unitOfWork)
        {
            _memberService = memberService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult> Index(int page = 1)
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                ViewBag.Error = "Tài khoản của bạn chưa được liên kết với bất kỳ công ty nào.";
                return View(new System.Collections.Generic.List<CompanyMemberDto>());
            }

            var company = _unitOfWork.Companies.GetById(companyId);
            var members = await _memberService.GetCompanyMembersAsync(companyId, userId);
            var (pagedMembers, pagination) = PaginationHelper.Paginate(members, page, 12, "blue");

            ViewBag.Company = company;
            ViewBag.CurrentRole = currentRole;
            ViewBag.CurrentUserId = userId;
            ViewBag.TotalCount = members.Count;
            ViewBag.Pagination = pagination;

            return View(pagedMembers);
        }

        [HttpPost]
        public ActionResult Index(object dummy = null)
        {
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Invite(InviteMemberDto dto, System.Collections.Generic.List<string> groupKeys, System.Collections.Generic.List<string> permissionKeys)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin công ty.";
                return RedirectToAction(nameof(Index));
            }

            var expanded = EmployerPermissionCatalog.Expand(groupKeys, permissionKeys);
            if (expanded.Any())
            {
                dto.Permissions = expanded;
                dto.CompanyRole = EmployerPermissionCatalog.InferRole(expanded);
            }

            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault();
                TempData["Error"] = firstError ?? "Dữ liệu gửi lên không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.InviteOrAddMemberAsync(companyId, dto, userId);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateRole(int memberUserId, string newRole)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin công ty.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.UpdateMemberRoleAsync(companyId, memberUserId, newRole, userId);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdatePermissions(int memberUserId, System.Collections.Generic.List<string> groupKeys, System.Collections.Generic.List<string> permissionKeys)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin công ty.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.UpdateMemberPermissionsAsync(companyId, memberUserId, groupKeys, permissionKeys, userId);
            TempData[result.Success ? "Success" : "Error"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Remove(int memberUserId)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin công ty.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.RemoveMemberAsync(companyId, memberUserId, userId);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Leave()
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (userId <= 0 || companyId <= 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin thành viên hoặc công ty.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.LeaveCompanyAsync(companyId, userId);
            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = result.Message;
            var user = _unitOfWork.Users.GetById(userId);
            return string.Equals(user?.Role, "CANDIDATE", StringComparison.OrdinalIgnoreCase)
                ? Redirect("/Candidate/Dashboard")
                : Redirect("/Employer/Dashboard");
        }

        private (int userId, int companyId, string currentRole) GetUserCompanyContext()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return (0, 0, string.Empty);
            }

            // Always read live membership from DB so role changes or member removals take effect immediately
            var membership = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.UserId == userId);
            if (membership == null)
            {
                return (userId, 0, string.Empty);
            }

            return (userId, membership.CompanyId, membership.CompanyRole ?? "HR_STAFF");
        }
    }
}
