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
    public class JobController : Controller
    {
        private readonly IJobService _jobService;
        private readonly IApplicationService _applicationService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly ICurationService _curationService;
        private readonly IUnitOfWork _unitOfWork;

        public JobController(
            IJobService jobService,
            IApplicationService applicationService,
            ISubscriptionService subscriptionService,
            ICurationService curationService,
            IUnitOfWork unitOfWork)
        {
            _jobService = jobService;
            _applicationService = applicationService;
            _subscriptionService = subscriptionService;
            _curationService = curationService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult> Index(string status = null, int page = 1)
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                ViewBag.Error = "Tài khoản của bạn chưa được liên kết với bất kỳ công ty nào.";
                return View(new System.Collections.Generic.List<EmployerJobItemDto>());
            }

            var allJobs = await _jobService.GetEmployerJobsAsync(companyId, null);
            var jobs = string.IsNullOrEmpty(status)
                ? allJobs
                : allJobs.Where(j => j.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();

            var (pagedJobs, pagination) = PaginationHelper.Paginate(jobs, page, 12, "blue");

            var company = _unitOfWork.Companies.GetById(companyId);
            ViewBag.CompanyStatus = company?.Status ?? "PENDING";
            ViewBag.CurrentRole = currentRole;
            ViewBag.CurrentStatus = status;
            ViewBag.TotalCount = allJobs.Count;
            ViewBag.PublishedCount = allJobs.Count(j => j.Status == "PUBLISHED");
            ViewBag.ClosedCount = allJobs.Count(j => j.Status == "CLOSED");
            ViewBag.ExpiredCount = allJobs.Count(j => j.Status == "EXPIRED");
            ViewBag.Pagination = pagination;
            var activeSub = _subscriptionService.GetActiveSubscription(companyId);
            ViewBag.RemainingBoosts = activeSub?.RemainingBoosts ?? 0;
            ViewBag.BoostedJobIds = _curationService.GetEffectiveJobPlacementsBySection("SEARCH_JOB_TOP").Keys.ToHashSet();

            return View(pagedJobs);
        }

        [HttpGet]
        public async Task<ActionResult> Detail(int id)
        {
            var (_, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Tài khoản của bạn chưa được liên kết với bất kỳ công ty nào.";
                return RedirectToAction(nameof(Index));
            }

            var allJobs = await _jobService.GetEmployerJobsAsync(companyId, null);
            var jobSummary = allJobs.FirstOrDefault(j => j.Id == id);
            var jobDetail = await _jobService.GetJobDetailForEditAsync(id, companyId);
            if (jobSummary == null || jobDetail == null)
            {
                TempData["Error"] = "Không tìm thấy tin tuyển dụng hoặc bạn không có quyền truy cập.";
                return RedirectToAction(nameof(Index));
            }

            var activeSub = _subscriptionService.GetActiveSubscription(companyId);
            var boostedIds = _curationService.GetEffectiveJobPlacementsBySection("SEARCH_JOB_TOP").Keys.ToHashSet();

            ViewBag.JobDetail = jobDetail;
            ViewBag.CurrentRole = currentRole;
            ViewBag.RemainingBoosts = activeSub?.RemainingBoosts ?? 0;
            ViewBag.IsBoosted = boostedIds.Contains(id);

            return View(jobSummary);
        }

        [HttpGet]
        public ActionResult Create()
        {
            var (_, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Tài khoản của bạn chưa được liên kết với bất kỳ công ty nào.";
                return RedirectToAction(nameof(Index));
            }

            if (currentRole != "ADMIN" && currentRole != "HR_MANAGER")
            {
                TempData["Error"] = "Chỉ Quản trị viên (ADMIN) hoặc Trưởng nhóm HR (HR_MANAGER) mới có quyền đăng tin tuyển dụng.";
                return RedirectToAction(nameof(Index));
            }

            var company = _unitOfWork.Companies.GetById(companyId);
            if (company == null || company.IsDeleted || company.Status != "APPROVED")
            {
                TempData["Error"] = "Công ty của bạn chưa được Admin phê duyệt (APPROVED), chưa thể đăng tin tuyển dụng.";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns();
            return View(new CreateJobDto { Deadline = DateTime.Today.AddDays(30) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CreateJobDto dto)
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin công ty.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(dto);
            }

            var result = await _jobService.CreateJobAsync(dto, companyId, userId);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                PopulateDropdowns();
                return View(dto);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            var (_, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Tài khoản của bạn chưa được liên kết với bất kỳ công ty nào.";
                return RedirectToAction(nameof(Index));
            }

            if (currentRole != "ADMIN" && currentRole != "HR_MANAGER")
            {
                TempData["Error"] = "Chỉ Quản trị viên (ADMIN) hoặc Trưởng nhóm HR (HR_MANAGER) mới có quyền chỉnh sửa tin tuyển dụng.";
                return RedirectToAction(nameof(Index));
            }

            var job = await _jobService.GetJobDetailForEditAsync(id, companyId);
            if (job == null)
            {
                TempData["Error"] = "Không tìm thấy tin tuyển dụng.";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns();

            var updateDto = new UpdateJobDto
            {
                Id = job.Id,
                Title = job.Title,
                LevelId = job.LevelId,
                JobType = job.JobType,
                Quantity = job.Quantity,
                Deadline = job.Deadline,
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                IsSalaryAgreement = job.IsSalaryAgreement,
                JobDescription = job.JobDescription,
                Requirements = job.Requirements,
                Benefits = job.Benefits,
                EducationLevel = job.EducationLevel,
                ExperienceRequired = job.ExperienceRequired,
                WorkProvince = job.WorkProvince,
                WorkWard = job.WorkWard,
                CategoryIds = job.CategoryIds,
                SubCategoryIds = job.SubCategoryIds,
                LocationIds = job.LocationIds
            };

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(UpdateJobDto dto)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(dto);
            }

            var result = await _jobService.UpdateJobAsync(dto, companyId, userId);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                PopulateDropdowns();
                return View(dto);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoostJob(int jobId)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin doanh nghiệp.";
                return RedirectToAction(nameof(Index));
            }

            var res = _subscriptionService.BoostJob(companyId, jobId, userId);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangeStatus(int jobId, string newStatus)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var result = await _jobService.ChangeJobStatusAsync(jobId, newStatus, companyId, userId);
            if (result.Success) TempData["Success"] = result.Message;
            else TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int jobId)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var result = await _jobService.DeleteJobAsync(jobId, companyId, userId);
            if (result.Success) TempData["Success"] = result.Message;
            else TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // ATS PIPELINE: QUẢN LÝ ỨNG VIÊN CỦA JOB
        // ==========================================

        [HttpGet]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public async Task<ActionResult> Candidates(int id, string status = null, int page = 1)
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            var job = _unitOfWork.Jobs.GetById(id);
            if (job == null || job.CompanyId != companyId || job.IsDeleted)
            {
                TempData["Error"] = "Tin tuyển dụng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            var candidates = await _applicationService.GetJobApplicationsAsync(id, companyId, status);
            var (pagedCandidates, pagination) = PaginationHelper.Paginate(candidates, page, 12, "blue");

            ViewBag.Job = job;
            ViewBag.CurrentRole = currentRole;
            ViewBag.CurrentStatus = status;
            ViewBag.Pagination = pagination;

            return View(pagedCandidates);
        }

        [HttpGet]
        public async Task<ActionResult> ApplicationDetail(int id)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var detail = await _applicationService.GetApplicationDetailAsync(id, companyId, userId);
            if (detail == null) { Response.StatusCode = 404; return Json(new { message = "Không tìm thấy hồ sơ." }, JsonRequestBehavior.AllowGet); }

            return Json(new { success = true, data = detail }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateApplicationStatus(UpdateApplicationStatusDto dto, int jobId)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var result = await _applicationService.UpdateApplicationStatusAsync(dto, companyId, userId);

            if (result.Success) TempData["Success"] = result.Message;
            else TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Candidates), new { id = jobId });
        }

        private void PopulateDropdowns()
        {
            ViewBag.Categories = _unitOfWork.Categories.GetAll().ToList();
            ViewBag.SubCategories = _unitOfWork.SubCategories.GetAll().OrderBy(s => s.CategoryId).ThenBy(s => s.Id).ToList();
            ViewBag.Locations = _unitOfWork.Locations.GetAll().ToList();
            ViewBag.Levels = _unitOfWork.Levels.GetAll().ToList();
        }

        private (int userId, int companyId, string currentRole) GetUserCompanyContext()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return (0, 0, string.Empty);

            // Always verify live membership from DB so role updates/removals apply immediately
            var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
            if (membership == null) return (userId, 0, string.Empty);

            return (userId, membership.CompanyId, membership.CompanyRole ?? "HR_STAFF");
        }
    }
}
