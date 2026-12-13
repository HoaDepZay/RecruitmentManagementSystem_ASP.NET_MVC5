using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Mvc;
using RMS.BLL.Services;
using RMS.Core.Interfaces;
using RMS.Web.Helpers;
using RMS.Web.Security;

namespace RMS.Web.Areas.Employer.Controllers
{
    [Authorize(Roles = "EMPLOYER,Employer")]
    public class PenaltyController : Controller
    {
        private readonly ITrustSafetyService _trustSafetyService;
        private readonly IUnitOfWork _unitOfWork;

        public PenaltyController(ITrustSafetyService trustSafetyService, IUnitOfWork unitOfWork)
        {
            _trustSafetyService = trustSafetyService;
            _unitOfWork = unitOfWork;
        }

        private (int userId, int companyId) GetUserCompanyContext()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return (0, 0);

            int companyId = 0;
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;
            if (!int.TryParse(companyIdClaim, out companyId) || companyId == 0)
            {
                var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
                if (membership != null) companyId = membership.CompanyId;
            }
            return (userId, companyId);
        }

        [HttpGet]
        public ActionResult Index()
        {
            var (_, companyId) = GetUserCompanyContext();
            if (companyId <= 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin doanh nghiệp.";
                return RedirectToAction("Index", "Dashboard", new { area = "Employer" });
            }

            ViewBag.Penalties = _trustSafetyService.GetCompanyPenalties(companyId);
            ViewBag.Appeals = _trustSafetyService.GetCompanyAppeals(companyId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SubmitAppeal(string targetType, int targetId, string reason, string evidenceNote)
        {
            var (userId, companyId) = GetUserCompanyContext();
            if (companyId <= 0 || userId <= 0)
            {
                TempData["Error"] = "Không xác định được doanh nghiệp của bạn.";
                return RedirectToAction(nameof(Index));
            }

            var (success, message) = await _trustSafetyService.SubmitPenaltyAppealAsync(companyId, userId, targetType, targetId, reason, evidenceNote);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Index));
        }
    }
}
