using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Candidate.Controllers
{
        [Authorize(Roles = "CANDIDATE,Candidate")]
    public class DashboardController : Controller
    {
        private readonly IApplicationService _applicationService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITrustSafetyService _trustSafetyService;

        public DashboardController(IApplicationService applicationService, IUnitOfWork unitOfWork, ITrustSafetyService trustSafetyService)
        {
            _applicationService = applicationService;
            _unitOfWork = unitOfWork;
            _trustSafetyService = trustSafetyService;
        }

        public async Task<ActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return Redirect("/Auth/Login");

            var candidate = GetCurrentCandidate();
            if (candidate == null) return Redirect("/Auth/Login");

            // Fetch applications of this candidate
            var applications = await _applicationService.GetCandidateApplicationsAsync(userId);
            var appliedCount = applications.Count;
            var viewedCount = applications.Count(a => a.Status == "VIEWED" || a.Status == "INTERVIEW");
            var interviewCount = applications.Count(a => a.Status == "INTERVIEW");

            // Saved jobs count
            var savedCount = _unitOfWork.SavedJobs.GetAll().Count(s => s.CandidateId == candidate.Id);

            // Followed companies count
            var followedCount = _unitOfWork.CandidateFollowedCompanies.GetAll().Count(f => f.CandidateId == candidate.Id);

            // CVs count
            var cvCount = _unitOfWork.CandidateCvs.GetAll().Count(c => c.CandidateId == candidate.Id && !c.IsDeleted);

            // Recent 5 applications
            var recentApplications = applications.OrderByDescending(a => a.AppliedAt).Take(5).ToList();

            // Recent jobs currently open
            var recentJobs = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted && j.Status == "PUBLISHED" && j.Deadline >= System.DateTime.Today)
                .OrderByDescending(j => j.CreatedAt)
                .Take(4)
                .ToList();

            var companyIds = recentJobs.Select(j => j.CompanyId).Distinct().ToList();
            var companies = _unitOfWork.Companies.GetAll()
                .Where(c => companyIds.Contains(c.Id))
                .ToDictionary(c => c.Id, c => c);

            ViewBag.Candidate = candidate;
            ViewBag.AppliedCount = appliedCount;
            ViewBag.ViewedCount = viewedCount;
            ViewBag.InterviewCount = interviewCount;
            ViewBag.SavedCount = savedCount;
            ViewBag.FollowedCount = followedCount;
            ViewBag.CvCount = cvCount;
            ViewBag.RecentApplications = recentApplications;
            ViewBag.RecentJobs = recentJobs;
            ViewBag.Companies = companies;

            return View();
        }

        public async Task<ActionResult> AppliedJobs(int page = 1)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return Redirect("/Auth/Login");

            var applications = await _applicationService.GetCandidateApplicationsAsync(userId);
            var (pagedApps, pagination) = PaginationHelper.Paginate(applications, page, 12, "blue");
            ViewBag.TotalCount = applications.Count;
            ViewBag.Pagination = pagination;
            ViewBag.OffersByAppId = _applicationService.GetLatestOffersByApplicationIds(pagedApps.Select(a => a.ApplicationId));
            return View(pagedApps);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> RespondOffer(int applicationId, bool accept, string note = null)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return Redirect("/Auth/Login");

            var result = await _applicationService.RespondToOfferAsync(applicationId, userId, accept, note);
            TempData[result.Success ? "Success" : "Error"] = result.Message;
            return RedirectToAction(nameof(AppliedJobs));
        }

        public async Task<ActionResult> InterviewInvitation(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return Redirect("/Auth/Login");

            var invitation = await _applicationService.GetCandidateInterviewInvitationAsync(id, userId);
            if (invitation == null) return HttpNotFound();

            return View(invitation);
        }

        public ActionResult SavedJobs(int page = 1)
        {
            var candidate = GetCurrentCandidate();
            if (candidate == null) return Redirect("/Auth/Login");

            var savedAll = _unitOfWork.SavedJobs.GetAll()
                .Where(s => s.CandidateId == candidate.Id)
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            var (saved, pagination) = PaginationHelper.Paginate(savedAll, page, 12, "blue");
            var jobIds = saved.Select(s => s.JobId).ToList();
            var jobs = _unitOfWork.Jobs.GetAll()
                .Where(j => jobIds.Contains(j.Id) && !j.IsDeleted)
                .ToDictionary(j => j.Id, j => j);

            var companyIds = jobs.Values.Select(j => j.CompanyId).Distinct().ToList();
            var companies = _unitOfWork.Companies.GetAll()
                .Where(c => companyIds.Contains(c.Id))
                .ToDictionary(c => c.Id, c => c);

            var jobLocations = _unitOfWork.JobLocations.GetAll()
                .Where(jl => jobIds.Contains(jl.JobId))
                .ToList();
            var locations = _unitOfWork.Locations.GetAll().ToDictionary(l => l.Id, l => l.Name);

            ViewBag.SavedList = saved;
            ViewBag.Jobs = jobs;
            ViewBag.Companies = companies;
            ViewBag.JobLocations = jobLocations;
            ViewBag.Locations = locations;
            ViewBag.TotalCount = savedAll.Count;
            ViewBag.Pagination = pagination;

            return View();
        }

        [HttpPost]
        public ActionResult UnsaveJob(int jobId)
        {
            var candidate = GetCurrentCandidate();
            if (candidate == null) return Json(new { success = false, message = "Vui lòng đăng nhập." }, JsonRequestBehavior.AllowGet);

            var saved = _unitOfWork.SavedJobs.GetAll()
                .FirstOrDefault(s => s.CandidateId == candidate.Id && s.JobId == jobId);

            if (saved != null)
            {
                _unitOfWork.SavedJobs.Remove(saved);
                _unitOfWork.Complete();
                return Json(new { success = true, message = "Đã bỏ lưu tin tuyển dụng thành công." }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { success = false, message = "Tin không nằm trong danh sách đã lưu." }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult FollowedCompanies(int page = 1)
        {
            var candidate = GetCurrentCandidate();
            if (candidate == null) return Redirect("/Auth/Login");

            var followedAll = _unitOfWork.CandidateFollowedCompanies.GetAll()
                .Where(f => f.CandidateId == candidate.Id)
                .OrderByDescending(f => f.FollowedAt)
                .ToList();

            var (followed, pagination) = PaginationHelper.Paginate(followedAll, page, 12, "blue");
            var companyIds = followed.Select(f => f.CompanyId).ToList();
            var companies = _unitOfWork.Companies.GetAll()
                .Where(c => companyIds.Contains(c.Id) && !c.IsDeleted)
                .ToDictionary(c => c.Id, c => c);

            // Active jobs count per company
            var activeJobs = _unitOfWork.Jobs.GetAll()
                .Where(j => companyIds.Contains(j.CompanyId) && j.Status == "PUBLISHED" && !j.IsDeleted)
                .GroupBy(j => j.CompanyId)
                .ToDictionary(g => g.Key, g => g.Count());

            ViewBag.Followed = followed;
            ViewBag.Companies = companies;
            ViewBag.ActiveJobs = activeJobs;
            ViewBag.TotalCount = followedAll.Count;
            ViewBag.Pagination = pagination;

            return View();
        }

        [HttpPost]
        public ActionResult UnfollowCompany(int companyId)
        {
            var candidate = GetCurrentCandidate();
            if (candidate == null) return Json(new { success = false, message = "Vui lòng đăng nhập." }, JsonRequestBehavior.AllowGet);

            var follow = _unitOfWork.CandidateFollowedCompanies.GetAll()
                .FirstOrDefault(f => f.CandidateId == candidate.Id && f.CompanyId == companyId);

            if (follow != null)
            {
                _unitOfWork.CandidateFollowedCompanies.Remove(follow);
                _unitOfWork.Complete();
                return Json(new { success = true, message = "Đã hủy theo dõi công ty." }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { success = false, message = "Bạn chưa theo dõi công ty này." }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult MyReports(int page = 1)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return Redirect("/Auth/Login");

            var all = _trustSafetyService.GetCandidateReports(userId);
            var (paged, pagination) = PaginationHelper.Paginate(all, page, 10, "emerald");
            ViewBag.Pagination = pagination;
            return View(paged);
        }

        private int GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdStr, out int userId) ? userId : 0;
        }

        private RMS.Core.Entities.Candidate GetCurrentCandidate()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return null;
            return _unitOfWork.Candidates.GetAll().FirstOrDefault(c => c.UserId == userId && !c.IsDeleted);
        }
    }
}
