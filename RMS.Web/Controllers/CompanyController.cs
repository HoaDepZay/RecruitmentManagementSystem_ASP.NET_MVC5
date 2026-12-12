using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.Web.Helpers;
using RMS.Web.Models;

namespace RMS.Web.Controllers
{
    public class CompanyController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICompanyReviewService _reviewService;
        private readonly IFollowCompanyService _followService;
        private readonly ICurationService _curationService;
        private readonly ITrustSafetyService _trustSafetyService;

        public CompanyController(
            IUnitOfWork unitOfWork,
            ICompanyReviewService reviewService,
            IFollowCompanyService followService,
            ICurationService curationService,
            ITrustSafetyService trustSafetyService)
        {
            _unitOfWork = unitOfWork;
            _reviewService = reviewService;
            _followService = followService;
            _curationService = curationService;
            _trustSafetyService = trustSafetyService;
        }

        // GET: /Company
        public async Task<ActionResult> Index(string search = null, int page = 1)
        {
            var companies = _unitOfWork.Companies.GetAll()
                .Where(c => !c.IsDeleted && (c.Status == "APPROVED" || c.Status == "ACTIVE" || c.Status == "PENDING"))
                .ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                companies = companies.Where(c => 
                    (c.CompanyName != null && c.CompanyName.ToLower().Contains(term)) ||
                    (c.Address != null && c.Address.ToLower().Contains(term))
                ).ToList();
            }

            var featuredPlacements = _curationService.GetEffectiveCompanyPlacementsBySection("COMPANY_FEATURED");
            companies = companies
                .OrderByDescending(c => featuredPlacements.ContainsKey(c.Id) ? featuredPlacements[c.Id].Priority : 0)
                .ThenByDescending(c => c.CreatedAt)
                .ToList();

            var (pagedCompanies, pagination) = PaginationHelper.Paginate(companies, page, 12, "emerald");
            var companyIds = pagedCompanies.Select(c => c.Id).ToList();

            // Count active jobs
            var activeJobs = _unitOfWork.Jobs.GetAll()
                .Where(j => companyIds.Contains(j.CompanyId) && j.Status == "PUBLISHED" && !j.IsDeleted && j.Deadline >= DateTime.Today)
                .GroupBy(j => j.CompanyId)
                .ToDictionary(g => g.Key, g => g.Count());

            // Get ratings
            var ratings = new Dictionary<int, CompanyRatingSummaryDto>();
            foreach (var id in companyIds)
            {
                ratings[id] = await _reviewService.GetRatingSummaryAsync(id);
            }

            ViewBag.ActiveJobs = activeJobs;
            ViewBag.Ratings = ratings;
            ViewBag.Search = search;
            ViewBag.Pagination = pagination;

            return View(pagedCompanies);
        }

        // GET: /Company/Detail/{id}
        public async Task<ActionResult> Detail(int id)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted || string.Equals(company.Status, "UNDER_REVIEW", StringComparison.OrdinalIgnoreCase) || string.Equals(company.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase))
            {
                return HttpNotFound();
            }

            // Active jobs of this company
            var jobs = _unitOfWork.Jobs.GetAll()
                .Where(j => j.CompanyId == id && j.Status == "PUBLISHED" && !j.IsDeleted && j.Deadline >= DateTime.Today)
                .OrderByDescending(j => j.CreatedAt)
                .ToList();

            var jobIds = jobs.Select(j => j.Id).ToList();
            var levels = _unitOfWork.Levels.GetAll().ToDictionary(l => l.Id, l => l.Name);
            var jobLocations = _unitOfWork.JobLocations.GetAll()
                .Where(jl => jobIds.Contains(jl.JobId))
                .ToList();
            var locations = _unitOfWork.Locations.GetAll().ToDictionary(l => l.Id, l => l.Name);

            // Follow and Review status for candidate
            var candidateId = GetCurrentCandidateId();
            bool isFollowing = false;
            bool hasApplied = false;
            CompanyReviewDto candidateReview = null;

            if (candidateId > 0)
            {
                isFollowing = await _followService.IsFollowingAsync(candidateId, id);

                // Check if candidate has applied to any job of this company
                hasApplied = _unitOfWork.Applications.GetAll()
                    .Any(a => a.CandidateId == candidateId && !a.IsDeleted &&
                              _unitOfWork.Jobs.GetAll().Any(j => j.Id == a.JobId && j.CompanyId == id && !j.IsDeleted));

                candidateReview = await _reviewService.GetCandidateReviewForCompanyAsync(candidateId, id);
            }

            // Follower count
            int followerCount = _unitOfWork.CandidateFollowedCompanies.GetAll()
                .Count(f => f.CompanyId == id);

            // Reviews and rating summary
            var ratingSummary = await _reviewService.GetRatingSummaryAsync(id);
            var reviews = await _reviewService.GetReviewsForCompanyAsync(id);

            ViewBag.Jobs = jobs;
            ViewBag.Levels = levels;
            ViewBag.JobLocations = jobLocations;
            ViewBag.Locations = locations;
            ViewBag.IsFollowing = isFollowing;
            ViewBag.HasApplied = hasApplied;
            ViewBag.CandidateReview = candidateReview;
            ViewBag.FollowerCount = followerCount;
            ViewBag.RatingSummary = ratingSummary;
            ViewBag.Reviews = reviews;
            ViewBag.CandidateId = candidateId;

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int? currentUserId = int.TryParse(userIdStr, out var uid) ? uid : (int?)null;
            ViewBag.ReportEligibility = await _trustSafetyService.CheckReportEligibilityAsync(currentUserId, "COMPANY", id);
            ViewBag.ReportReasons = _trustSafetyService.GetReasonCatalog();

            return View(company);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Report(int companyId, string reason, string description, string? suspectContact, List<HttpPostedFileBase>? evidenceFiles)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId) || userId <= 0)
            {
                var msg = "Vui lòng đăng nhập tài khoản Ứng viên (đã ứng tuyển vào doanh nghiệp trong 7 ngày gần nhất) để gửi báo cáo.";
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
                TempData["Error"] = msg;
                return RedirectToAction(nameof(Detail), new { id = companyId });
            }

            var inputs = new List<EvidenceUploadInput>();
            if (evidenceFiles != null)
            {
                foreach (var file in evidenceFiles.Take(5))
                {
                    if (file != null && file.ContentLength > 0)
                    {
                        inputs.Add(new EvidenceUploadInput
                        {
                            Stream = file.InputStream,
                            FileName = file.FileName,
                            ContentType = file.ContentType,
                            Length = file.ContentLength
                        });
                    }
                }
            }

            var (success, message, _) = await _trustSafetyService.SubmitReportAsync(userId, new SubmitReportRequestDto
            {
                TargetType = "COMPANY",
                TargetId = companyId,
                Reason = reason,
                Description = description,
                SuspectContact = suspectContact,
                EvidenceFiles = inputs
            });

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { success, message }, JsonRequestBehavior.AllowGet);

            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Detail), new { id = companyId });
        }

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
