using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Controllers
{
    /// <summary>
    /// Controller quản lý Follow Company (Theo dõi Công ty).
    /// Xử lý UC-C07.
    /// </summary>
    [Authorize]
    public class FollowCompanyController : Controller
    {
        private readonly IFollowCompanyService _followService;
        private readonly IUnitOfWork _unitOfWork;

        public FollowCompanyController(
            IFollowCompanyService followService,
            IUnitOfWork unitOfWork)
        {
            _followService = followService;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// POST /FollowCompany/Toggle?companyId={id} - AJAX Follow/Unfollow công ty
        /// Trả về: { success, message, isFollowing }
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> Toggle(int companyId)
        {
            if (User.IsInRole("ADMIN") || User.IsInRole("Admin"))
            {
                return Json(new { success = false, message = "Bạn đang đăng nhập với tài khoản Quản trị viên (Admin). Admin không thể theo dõi doanh nghiệp." }, JsonRequestBehavior.AllowGet);
            }

            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để theo dõi công ty." }, JsonRequestBehavior.AllowGet);
            }

            var result = await _followService.ToggleFollowAsync(candidateId, companyId);
            return Json(new
            {
                success = result.Success,
                message = result.Message,
                isFollowing = result.Data
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// GET /FollowCompany/GetFollowed - Danh sách công ty đang follow
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> GetFollowed()
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            var companyIds = await _followService.GetFollowedCompanyIdsAsync(candidateId);

            // Lấy thông tin chi tiết các công ty
            var companies = _unitOfWork.Companies.GetAll()
                .Where(c => companyIds.Contains(c.Id) && !c.IsDeleted)
                .Select(c => new
                {
                    c.Id,
                    c.CompanyName,
                    c.LogoUrl,
                    c.Address,
                    c.Status
                })
                .ToList();

            // Nếu là AJAX request, trả JSON
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, companies }, JsonRequestBehavior.AllowGet);
            }

            return View(companies);
        }

        /// <summary>
        /// POST /FollowCompany/IsFollowing?companyId={id} - AJAX kiểm tra trạng thái follow
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> IsFollowing(int companyId)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0)
            {
                return Json(new { isFollowing = false }, JsonRequestBehavior.AllowGet);
            }

            var isFollowing = await _followService.IsFollowingAsync(candidateId, companyId);
            return Json(new { isFollowing }, JsonRequestBehavior.AllowGet);
        }

        // Helpers
        private int GetCurrentCandidateId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId) || userId == 0) return 0;

            var candidate = _unitOfWork.Candidates.GetAll()
                .FirstOrDefault(c => c.UserId == userId && !c.IsDeleted);
            return candidate?.Id ?? 0;
        }
    }
}
