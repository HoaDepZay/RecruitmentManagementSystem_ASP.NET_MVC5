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
using RMS.Web.Models;
using RMS.Web.ViewComponents;
using RMS.Web.ViewModels;

namespace RMS.Web.Controllers
{
    public class JobController : Controller
    {
        private readonly IJobService _jobService;
        private readonly IApplicationService _applicationService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITrustSafetyService _trustSafetyService;

        public JobController(
            IJobService jobService,
            IApplicationService applicationService,
            IUnitOfWork unitOfWork,
            ITrustSafetyService trustSafetyService)
        {
            _jobService = jobService;
            _applicationService = applicationService;
            _unitOfWork = unitOfWork;
            _trustSafetyService = trustSafetyService;
        }

        [HttpGet]
        public async Task<ActionResult> Index(
            string q = "",
            int? categoryId = null,
            int? subCategoryId = null,
            List<int> subCategoryIds = null,
            int? locationId = null,
            int? levelId = null,
            string jobType = null,
            decimal? salaryMin = null,
            string sortBy = "priority",
            int page = 1)
        {
            var selectedSubIds = new List<int>();
            if (subCategoryIds != null && subCategoryIds.Any())
                selectedSubIds.AddRange(subCategoryIds.Distinct());
            if (subCategoryId.HasValue && !selectedSubIds.Contains(subCategoryId.Value))
                selectedSubIds.Add(subCategoryId.Value);

            var filter = new JobFilterDto
            {
                Keyword = q,
                CategoryId = categoryId,
                SubCategoryId = subCategoryId,
                SubCategoryIds = selectedSubIds,
                LocationId = locationId,
                LevelId = levelId,
                JobType = jobType,
                SalaryMin = salaryMin,
                SortBy = sortBy ?? "priority",
                Page = page,
                PageSize = 12
            };

            var jobs = await _jobService.SearchPublicJobsAsync(filter);

            var allCategories = _unitOfWork.Categories.GetAll().OrderBy(c => c.Name).ToList();
            var allSubCategories = _unitOfWork.SubCategories.GetAll()
                .OrderBy(s => s.CategoryId)
                .ThenBy(s => s.Name)
                .ToList();

            ViewBag.Categories = allCategories;
            ViewBag.SubCategories = allSubCategories;
            ViewBag.Locations = _unitOfWork.Locations.GetAll().ToList();
            ViewBag.Levels = _unitOfWork.Levels.GetAll().ToList();

            ViewBag.Keyword = q;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedSubCategory = subCategoryId;
            ViewBag.SelectedSubCategoryIds = selectedSubIds;
            ViewBag.SelectedLocation = locationId;
            ViewBag.SelectedLevel = levelId;
            ViewBag.SelectedJobType = jobType;
            ViewBag.SelectedSalaryMin = salaryMin;
            ViewBag.SelectedSortBy = filter.SortBy;
            ViewBag.TotalCount = filter.TotalCount;
            ViewBag.Pagination = new PaginationViewModel
            {
                CurrentPage = page < 1 ? 1 : page,
                PageSize = filter.PageSize,
                TotalItems = filter.TotalCount,
                TotalPages = Math.Max(1, (int)Math.Ceiling(filter.TotalCount / (double)filter.PageSize)),
                AccentColor = "emerald"
            };

            return View(jobs);
        }

        [HttpGet]
        public async Task<ActionResult> Detail(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));

            int? candidateUserId = GetCurrentUserId();
            var job = await _jobService.GetPublicJobDetailAsync(id, candidateUserId);
            if (job == null) return HttpNotFound();

            var candidateCvs = new List<CandidateCv>();
            var savedJobIds = new HashSet<int>();

            if (candidateUserId.HasValue)
            {
                var candidate = _unitOfWork.Candidates.GetAll()
                    .FirstOrDefault(c => c.UserId == candidateUserId.Value && !c.IsDeleted);
                if (candidate != null)
                {
                    candidateCvs = _unitOfWork.CandidateCvs.GetAll()
                        .Where(cv => cv.CandidateId == candidate.Id && !cv.IsDeleted)
                        .OrderByDescending(cv => cv.IsDefault)
                        .ToList();
                    savedJobIds = _unitOfWork.SavedJobs.GetAll()
                        .Where(s => s.CandidateId == candidate.Id)
                        .Select(s => s.JobId)
                        .ToHashSet();
                }
            }

            var locations = _unitOfWork.Locations.GetAll().OrderBy(l => l.Id).ToList();
            var categories = _unitOfWork.Categories.GetAll()
                .Where(c => !string.Equals(c.Name, "Back end", StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.Id)
                .ToList();

            var relatedJobs = BuildRelatedJobs(job, locations, savedJobIds);

            ViewBag.ReportEligibility = await _trustSafetyService.CheckReportEligibilityAsync(candidateUserId, "JOB", id);
            ViewBag.ReportReasons = _trustSafetyService.GetReasonCatalog();

            var vm = new JobDetailPageViewModel
            {
                Job = job,
                CandidateCvs = candidateCvs,
                Locations = locations,
                Categories = categories,
                RelatedJobs = relatedJobs
            };

            return View(vm);
        }

        private List<JobCardModel> BuildRelatedJobs(JobDetailDto currentJob, List<Location> locationsList, HashSet<int> savedJobIds)
        {
            var today = DateTime.Today;
            var allPublished = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted && j.Status == "PUBLISHED" && j.Deadline >= today && j.Id != currentJob.Id)
                .ToList();

            var catJobIds = new HashSet<int>();
            if (currentJob.CategoryIds.Any())
            {
                catJobIds = _unitOfWork.JobCategories.GetAll()
                    .Where(jc => currentJob.CategoryIds.Contains(jc.CategoryId))
                    .Select(jc => jc.JobId)
                    .ToHashSet();
            }

            var ordered = allPublished
                .OrderByDescending(j => j.CompanyId == currentJob.CompanyId ? 2 : (catJobIds.Contains(j.Id) ? 1 : 0))
                .ThenByDescending(j => j.CreatedAt)
                .Take(6)
                .ToList();

            var compIds = ordered.Select(j => j.CompanyId).Distinct().ToList();
            var companies = _unitOfWork.Companies.GetAll()
                .Where(c => compIds.Contains(c.Id))
                .ToDictionary(c => c.Id);
            var levels = _unitOfWork.Levels.GetAll().ToDictionary(l => l.Id, l => l.Name);
            var locationsById = locationsList.ToDictionary(l => l.Id, l => l.Name);
            var jobLocs = _unitOfWork.JobLocations.GetAll()
                .Where(jl => ordered.Select(o => o.Id).Contains(jl.JobId))
                .GroupBy(jl => jl.JobId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.LocationId).ToList());

            return ordered.Select(j =>
            {
                companies.TryGetValue(j.CompanyId, out var comp);
                var locName = "Toàn quốc";
                if (jobLocs.TryGetValue(j.Id, out var lIds) && lIds.Any() && locationsById.TryGetValue(lIds[0], out var ln))
                {
                    locName = ln;
                }
                else if (!string.IsNullOrWhiteSpace(j.WorkProvince))
                {
                    locName = j.WorkProvince;
                }

                string salaryText = "Thỏa thuận";
                if (!j.IsSalaryAgreement && (j.SalaryMin.HasValue || j.SalaryMax.HasValue))
                {
                    string Fmt(decimal v) => v >= 1000000m ? ((v / 1000000m) % 1 == 0 ? $"{v / 1000000m:0}" : $"{v / 1000000m:0.#}") : $"{v:N0}";
                    salaryText = j.SalaryMin.HasValue && j.SalaryMax.HasValue
                        ? $"{Fmt(j.SalaryMin.Value)} - {Fmt(j.SalaryMax.Value)} triệu"
                        : (j.SalaryMax.HasValue ? $"Tới {Fmt(j.SalaryMax.Value)} triệu" : $"Từ {Fmt(j.SalaryMin.Value)} triệu");
                }

                return new JobCardModel
                {
                    Id = j.Id,
                    CompanyId = j.CompanyId,
                    Title = j.Title,
                    CompanyName = comp?.CompanyName ?? "Doanh nghiệp",
                    CompanyLogoUrl = comp?.LogoUrl,
                    LocationName = locName,
                    SalaryText = salaryText,
                    SalaryMax = j.SalaryMax,
                    JobType = j.JobType,
                    LevelName = j.LevelId.HasValue && levels.ContainsKey(j.LevelId.Value) ? levels[j.LevelId.Value] : null,
                    Deadline = j.Deadline,
                    IsSaved = savedJobIds.Contains(j.Id),
                    IsHot = false,
                    Variant = "compact"
                };
            }).ToList();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Apply(ApplyJobDto dto)
        {
            if (User.IsInRole("ADMIN") || User.IsInRole("Admin"))
            {
                TempData["Error"] = "Bạn đang đăng nhập với tài khoản Quản trị viên (Admin). Admin không thể thực hiện ứng tuyển việc làm.";
                return RedirectToAction(nameof(Detail), new { id = dto.JobId });
            }

            var candidateUserId = GetCurrentUserId();
            if (!candidateUserId.HasValue)
            {
                return Redirect($"/Auth/Login?returnUrl=/Job/Detail/{dto.JobId}");
            }

            var result = await _applicationService.ApplyJobAsync(dto, candidateUserId.Value);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(Detail), new { id = dto.JobId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ToggleSave(int id)
        {
            if (User.IsInRole("ADMIN") || User.IsInRole("Admin"))
            {
                return Json(new { success = false, message = "Bạn đang đăng nhập với tài khoản Quản trị viên (Admin). Admin không thể thực hiện lưu tin tuyển dụng." }, JsonRequestBehavior.AllowGet);
            }

            var candidateUserId = GetCurrentUserId();
            if (!candidateUserId.HasValue)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập tài khoản Ứng viên để lưu tin." }, JsonRequestBehavior.AllowGet);
            }

            var result = await _applicationService.ToggleSaveJobAsync(id, candidateUserId.Value);
            return Json(new { success = result.Success, message = result.Message, isSaved = result.Data }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Report(int jobId, string reason, string description, string? suspectContact, List<HttpPostedFileBase>? evidenceFiles)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                var msg = "Vui lòng đăng nhập tài khoản Ứng viên (đã ứng tuyển trong 7 ngày gần nhất) để gửi báo cáo.";
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
                TempData["Error"] = msg;
                return RedirectToAction(nameof(Detail), new { id = jobId });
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

            var (success, message, _) = await _trustSafetyService.SubmitReportAsync(userId.Value, new SubmitReportRequestDto
            {
                TargetType = "JOB",
                TargetId = jobId,
                Reason = reason,
                Description = description,
                SuspectContact = suspectContact,
                EvidenceFiles = inputs
            });

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success, message }, JsonRequestBehavior.AllowGet);
            }

            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Detail), new { id = jobId });
        }

        private int? GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId)) return userId;
            return null;
        }
    }
}
