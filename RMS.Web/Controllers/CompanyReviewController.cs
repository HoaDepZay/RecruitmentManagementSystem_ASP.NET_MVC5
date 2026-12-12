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
using RMS.Web.ViewModels;

namespace RMS.Web.Controllers
{
    /// <summary>
    /// Controller quản lý đánh giá công ty bởi ứng viên.
    /// Xử lý UC-C06.
    /// </summary>
    public class CompanyReviewController : Controller
    {
        private readonly ICompanyReviewService _reviewService;
        private readonly IUnitOfWork _unitOfWork;

        public CompanyReviewController(
            ICompanyReviewService reviewService,
            IUnitOfWork unitOfWork)
        {
            _reviewService = reviewService;
            _unitOfWork = unitOfWork;
        }

        /// <summary>GET /CompanyReview/Create?companyId={id} - Form tạo đánh giá</summary>
        [HttpGet]
        [Authorize(Roles = "CANDIDATE,Candidate")]
        public async Task<ActionResult> Create(int companyId)
        {
            var company = _unitOfWork.Companies.GetById(companyId);
            if (company == null || company.IsDeleted) return HttpNotFound();

            var viewModel = new CompanyReviewViewModel
            {
                CompanyId = companyId,
                CompanyName = company.CompanyName,
                CompanyLogoUrl = company.LogoUrl,
                ReviewId = null
            };

            return View(viewModel);
        }

        /// <summary>POST /CompanyReview/Create - Lưu đánh giá mới</summary>
        [HttpPost]
        [Authorize(Roles = "CANDIDATE,Candidate")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CompanyReviewViewModel model)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                var company = _unitOfWork.Companies.GetById(model.CompanyId);
                model.CompanyName = company?.CompanyName;
                model.CompanyLogoUrl = company?.LogoUrl;
                return View(model);
            }

            var dto = new CreateCompanyReviewDto
            {
                CompanyId = model.CompanyId,
                Rating = model.Rating,
                Title = model.Title,
                Content = model.Content,
                IsAnonymous = model.IsAnonymous
            };

            var result = await _reviewService.CreateReviewAsync(candidateId, dto);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                var company = _unitOfWork.Companies.GetById(model.CompanyId);
                model.CompanyName = company?.CompanyName;
                model.CompanyLogoUrl = company?.LogoUrl;
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("Detail", "Company", new { id = model.CompanyId });
        }

        /// <summary>GET /CompanyReview/Edit/{id} - Form chỉnh sửa đánh giá</summary>
        [HttpGet]
        [Authorize(Roles = "CANDIDATE,Candidate")]
        public async Task<ActionResult> Edit(int id)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            var review = await _reviewService.GetCandidateReviewForCompanyAsync(candidateId, 0);
            // Lấy review cụ thể theo reviewId
            var reviewEntity = _unitOfWork.CompanyReviews.GetById(id);
            if (reviewEntity == null || reviewEntity.CandidateId != candidateId)
            {
                return new HttpStatusCodeResult(403);
            }

            var company = _unitOfWork.Companies.GetById(reviewEntity.CompanyId);

            var viewModel = new CompanyReviewViewModel
            {
                ReviewId = reviewEntity.Id,
                CompanyId = reviewEntity.CompanyId,
                CompanyName = company?.CompanyName,
                CompanyLogoUrl = company?.LogoUrl,
                Rating = reviewEntity.Rating,
                Title = reviewEntity.Title,
                Content = reviewEntity.Content,
                IsAnonymous = reviewEntity.IsAnonymous
            };

            return View(viewModel);
        }

        /// <summary>POST /CompanyReview/Edit/{id} - Lưu chỉnh sửa đánh giá</summary>
        [HttpPost]
        [Authorize(Roles = "CANDIDATE,Candidate")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, CompanyReviewViewModel model)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                var company = _unitOfWork.Companies.GetById(model.CompanyId);
                model.CompanyName = company?.CompanyName;
                model.CompanyLogoUrl = company?.LogoUrl;
                return View(model);
            }

            var dto = new UpdateCompanyReviewDto
            {
                Rating = model.Rating,
                Title = model.Title,
                Content = model.Content,
                IsAnonymous = model.IsAnonymous
            };

            var result = await _reviewService.UpdateReviewAsync(id, candidateId, dto);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                var company = _unitOfWork.Companies.GetById(model.CompanyId);
                model.CompanyName = company?.CompanyName;
                model.CompanyLogoUrl = company?.LogoUrl;
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("Detail", "Company", new { id = model.CompanyId });
        }

        /// <summary>
        /// POST /CompanyReview/Hide/{id} - AJAX ẩn review (Admin only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult> Hide(int id)
        {
            var result = await _reviewService.HideReviewAsync(id);
            return Json(new { success = result.Success, message = result.Message }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// POST /CompanyReview/Show/{id} - AJAX hiện lại review (Admin only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult> Show(int id)
        {
            var result = await _reviewService.ShowReviewAsync(id);
            return Json(new { success = result.Success, message = result.Message }, JsonRequestBehavior.AllowGet);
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
