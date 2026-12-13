using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Mvc;
using RMS.BLL.Services;
using RMS.Core.Interfaces;
using RMS.Web.Helpers;

namespace RMS.Web.Areas.Employer.Controllers
{
    [Authorize(Roles = "EMPLOYER,Employer")]
    public class ReviewController : Controller
    {
        private readonly ICompanyReviewService _reviewService;
        private readonly IUnitOfWork _unitOfWork;

        public ReviewController(ICompanyReviewService reviewService, IUnitOfWork unitOfWork)
        {
            _reviewService = reviewService;
            _unitOfWork = unitOfWork;
        }

        private int GetCompanyId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return 0;

            var companyIdClaim = User.FindFirst("CompanyId")?.Value;
            if (int.TryParse(companyIdClaim, out int cid) && cid > 0) return cid;

            return _unitOfWork.CompanyMembers.GetAll()
                .Where(m => m.UserId == userId)
                .Select(m => m.CompanyId)
                .FirstOrDefault();
        }

        [HttpGet]
        public async Task<ActionResult> Index()
        {
            int companyId = GetCompanyId();
            if (companyId <= 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin doanh nghiệp.";
                return RedirectToAction("Index", "Dashboard", new { area = "Employer" });
            }

            var reviews = await _reviewService.GetReviewsForCompanyAsync(companyId);
            ViewBag.RatingSummary = await _reviewService.GetRatingSummaryAsync(companyId);
            return View(reviews);
        }
    }
}
