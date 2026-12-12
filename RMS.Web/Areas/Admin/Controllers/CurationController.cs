using System;
using System.Linq;
using System.Security.Claims;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;
using RMS.Web.Helpers;

using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("CURATION.VIEW")]
    public class CurationController : Controller
    {
        private readonly ICurationService _curationService;
        private readonly IUnitOfWork _unitOfWork;

        public CurationController(ICurationService curationService, IUnitOfWork unitOfWork)
        {
            _curationService = curationService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public ActionResult Index(string tab = "jobs", string section = "", string filter = "", int page = 1)
        {
            var sections = _curationService.GetAllSections();
            var jobSections = sections.Where(s => s.TargetType == "JOB").ToList();
            var companySections = sections.Where(s => s.TargetType == "COMPANY").ToList();

            ViewBag.Tab = tab;
            ViewBag.SectionCode = section;
            ViewBag.Filter = filter;
            ViewBag.AllSections = sections;
            ViewBag.JobSections = jobSections;
            ViewBag.CompanySections = companySections;

            if (string.Equals(tab, "companies", StringComparison.OrdinalIgnoreCase))
            {
                var companyPlacements = _curationService.GetCompanyPlacements(section, filter);
                var (paged, pagination) = PaginationHelper.Paginate(companyPlacements, page, 12, "indigo");
                ViewBag.Pagination = pagination;
                ViewBag.CompanyPlacements = paged;
                ViewBag.JobPlacements = _curationService.GetJobPlacements(null, "ACTIVE");
            }
            else
            {
                var jobPlacements = _curationService.GetJobPlacements(section, filter);
                var (paged, pagination) = PaginationHelper.Paginate(jobPlacements, page, 12, "indigo");
                ViewBag.Pagination = pagination;
                ViewBag.JobPlacements = paged;
                ViewBag.CompanyPlacements = _curationService.GetCompanyPlacements(null, "ACTIVE");
            }

            return View();
        }

        [HttpGet]
        [RequirePermission("CURATION.MANAGE")]
        public ActionResult CreateJob()
        {
            var sections = _curationService.GetAllSections().Where(s => s.TargetType == "JOB").ToList();
            ViewBag.JobSections = sections;
            ViewBag.InitialJobs = QueryJobs("", 20);
            return View(new CreateJobPlacementDto { Priority = 100, BadgeText = "HOT", BadgeColor = "rose" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("CURATION.MANAGE")]
        public ActionResult CreateJob(CreateJobPlacementDto dto, string badgePreset = "HOT|rose")
        {
            ApplyJobBadgePreset(dto, badgePreset);
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Vui lòng chọn đầy đủ Tin tuyển dụng và Section hiển thị.";
                ViewBag.JobSections = _curationService.GetAllSections().Where(s => s.TargetType == "JOB").ToList();
                ViewBag.InitialJobs = QueryJobs("", 20);
                return View(dto);
            }

            var res = _curationService.AddOrUpdateJobPlacement(dto, GetCurrentAdminId(), "ADMIN_MANUAL");
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                ViewBag.JobSections = _curationService.GetAllSections().Where(s => s.TargetType == "JOB").ToList();
                ViewBag.InitialJobs = QueryJobs("", 20);
                return View(dto);
            }

            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "jobs" });
        }

        [HttpGet]
        [RequirePermission("CURATION.MANAGE")]
        public ActionResult EditJob(int id)
        {
            var entity = _unitOfWork.JobPlacements.GetById(id);
            if (entity == null)
            {
                TempData["Error"] = "Không tìm thấy đề xuất tin tuyển dụng.";
                return RedirectToAction(nameof(Index), new { tab = "jobs" });
            }

            var initialJobs = QueryJobs("", 20);
            if (!initialJobs.Any(x => x.Value == entity.JobId.ToString()))
            {
                var job = _unitOfWork.Jobs.GetById(entity.JobId);
                if (job != null)
                {
                    var comp = _unitOfWork.Companies.GetById(job.CompanyId);
                    initialJobs.Insert(0, new RMS.Web.ViewModels.DropdownItemViewModel
                    {
                        Value = job.Id.ToString(),
                        Text = job.Title,
                        Subtext = $"{comp?.CompanyName ?? "N/A"} • Hạn {job.Deadline:dd/MM/yyyy}"
                    });
                }
            }

            ViewBag.EditingId = id;
            ViewBag.JobSections = _curationService.GetAllSections().Where(s => s.TargetType == "JOB").ToList();
            ViewBag.InitialJobs = initialJobs;

            return View("CreateJob", new CreateJobPlacementDto
            {
                JobId = entity.JobId,
                SectionId = entity.SectionId,
                Priority = entity.Priority,
                BadgeText = entity.BadgeText,
                BadgeColor = entity.BadgeColor ?? "rose",
                StartAt = entity.StartAt,
                EndAt = entity.EndAt
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("CURATION.MANAGE")]
        public ActionResult EditJob(int id, CreateJobPlacementDto dto, string badgePreset = "HOT|rose")
        {
            ApplyJobBadgePreset(dto, badgePreset);
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Vui lòng chọn đầy đủ Tin tuyển dụng và Section hiển thị.";
                ViewBag.EditingId = id;
                ViewBag.JobSections = _curationService.GetAllSections().Where(s => s.TargetType == "JOB").ToList();
                ViewBag.InitialJobs = QueryJobs("", 20);
                return View("CreateJob", dto);
            }

            var res = _curationService.UpdateJobPlacement(id, dto);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                ViewBag.EditingId = id;
                ViewBag.JobSections = _curationService.GetAllSections().Where(s => s.TargetType == "JOB").ToList();
                ViewBag.InitialJobs = QueryJobs("", 20);
                return View("CreateJob", dto);
            }

            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "jobs" });
        }

        [HttpGet]
        [RequirePermission("CURATION.MANAGE")]
        public ActionResult CreateCompany()
        {
            var sections = _curationService.GetAllSections().Where(s => s.TargetType == "COMPANY").ToList();
            ViewBag.CompanySections = sections;
            ViewBag.InitialCompanies = QueryCompanies("", 20);
            return View(new CreateCompanyPlacementDto { Priority = 100, BadgeText = "TOP BRAND" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("CURATION.MANAGE")]
        public ActionResult CreateCompany(CreateCompanyPlacementDto dto, string badgePreset = "TOP BRAND|amber")
        {
            if (!string.IsNullOrWhiteSpace(badgePreset))
            {
                var parts = badgePreset.Split('|');
                dto.BadgeText = parts[0].Trim();
            }
            else
            {
                dto.BadgeText = null;
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Vui lòng chọn đầy đủ Doanh nghiệp và Section hiển thị.";
                ViewBag.CompanySections = _curationService.GetAllSections().Where(s => s.TargetType == "COMPANY").ToList();
                ViewBag.InitialCompanies = QueryCompanies("", 20);
                return View(dto);
            }

            var res = _curationService.AddOrUpdateCompanyPlacement(dto, GetCurrentAdminId(), "ADMIN_MANUAL");
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                ViewBag.CompanySections = _curationService.GetAllSections().Where(s => s.TargetType == "COMPANY").ToList();
                ViewBag.InitialCompanies = QueryCompanies("", 20);
                return View(dto);
            }

            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "companies" });
        }

        [HttpGet]
        [RequirePermission("CURATION.MANAGE")]
        public ActionResult EditCompany(int id)
        {
            var entity = _unitOfWork.CompanyPlacements.GetById(id);
            if (entity == null)
            {
                TempData["Error"] = "Không tìm thấy đề xuất nhà tuyển dụng.";
                return RedirectToAction(nameof(Index), new { tab = "companies" });
            }

            var initialCompanies = QueryCompanies("", 20);
            if (!initialCompanies.Any(x => x.Value == entity.CompanyId.ToString()))
            {
                var comp = _unitOfWork.Companies.GetById(entity.CompanyId);
                if (comp != null)
                {
                    initialCompanies.Insert(0, new RMS.Web.ViewModels.DropdownItemViewModel
                    {
                        Value = comp.Id.ToString(),
                        Text = comp.CompanyName,
                        Subtext = $"MST: {comp.TaxCode} • {comp.WorkArea ?? comp.Address}"
                    });
                }
            }

            ViewBag.EditingId = id;
            ViewBag.CompanySections = _curationService.GetAllSections().Where(s => s.TargetType == "COMPANY").ToList();
            ViewBag.InitialCompanies = initialCompanies;

            return View("CreateCompany", new CreateCompanyPlacementDto
            {
                CompanyId = entity.CompanyId,
                SectionId = entity.SectionId,
                Priority = entity.Priority,
                BadgeText = entity.BadgeText,
                StartAt = entity.StartAt,
                EndAt = entity.EndAt
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("CURATION.MANAGE")]
        public ActionResult EditCompany(int id, CreateCompanyPlacementDto dto, string badgePreset = "TOP BRAND|amber")
        {
            if (!string.IsNullOrWhiteSpace(badgePreset))
            {
                var parts = badgePreset.Split('|');
                dto.BadgeText = parts[0].Trim();
            }
            else
            {
                dto.BadgeText = null;
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Vui lòng chọn đầy đủ Doanh nghiệp và Section hiển thị.";
                ViewBag.EditingId = id;
                ViewBag.CompanySections = _curationService.GetAllSections().Where(s => s.TargetType == "COMPANY").ToList();
                ViewBag.InitialCompanies = QueryCompanies("", 20);
                return View("CreateCompany", dto);
            }

            var res = _curationService.UpdateCompanyPlacement(id, dto);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                ViewBag.EditingId = id;
                ViewBag.CompanySections = _curationService.GetAllSections().Where(s => s.TargetType == "COMPANY").ToList();
                ViewBag.InitialCompanies = QueryCompanies("", 20);
                return View("CreateCompany", dto);
            }

            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "companies" });
        }

        [HttpGet]
        public ActionResult SearchJobs(string q = "")
        {
            return Json(QueryJobs(q, 25), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult SearchCompanies(string q = "")
        {
            return Json(QueryCompanies(q, 25), JsonRequestBehavior.AllowGet);
        }

        private System.Collections.Generic.List<RMS.Web.ViewModels.DropdownItemViewModel> QueryJobs(string q, int take)
        {
            var companiesDict = _unitOfWork.Companies.GetAll()
                .Where(c => !c.IsDeleted && c.Status == "APPROVED")
                .ToDictionary(c => c.Id, c => c.CompanyName);

            var query = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted && j.Status == "PUBLISHED" && j.Deadline >= DateTime.Today && companiesDict.ContainsKey(j.CompanyId));

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLower();
                query = query.Where(j =>
                    (j.Title != null && j.Title.ToLower().Contains(term)) ||
                    companiesDict[j.CompanyId].ToLower().Contains(term));
            }

            return query
                .OrderByDescending(j => j.CreatedAt)
                .Take(take)
                .Select(j => new RMS.Web.ViewModels.DropdownItemViewModel
                {
                    Value = j.Id.ToString(),
                    Text = j.Title,
                    Subtext = $"{companiesDict[j.CompanyId]} • Hạn {j.Deadline:dd/MM/yyyy}"
                })
                .ToList();
        }

        private System.Collections.Generic.List<RMS.Web.ViewModels.DropdownItemViewModel> QueryCompanies(string q, int take)
        {
            var query = _unitOfWork.Companies.GetAll()
                .Where(c => !c.IsDeleted && c.Status == "APPROVED");

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLower();
                query = query.Where(c =>
                    (c.CompanyName != null && c.CompanyName.ToLower().Contains(term)) ||
                    (c.TaxCode != null && c.TaxCode.ToLower().Contains(term)));
            }

            return query
                .OrderByDescending(c => c.CreatedAt)
                .Take(take)
                .Select(c => new RMS.Web.ViewModels.DropdownItemViewModel
                {
                    Value = c.Id.ToString(),
                    Text = c.CompanyName,
                    Subtext = $"MST: {c.TaxCode} • {c.WorkArea ?? c.Address}"
                })
                .ToList();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddJobPlacement(CreateJobPlacementDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu đề xuất tin không hợp lệ.";
                return RedirectToAction(nameof(Index), new { tab = "jobs" });
            }

            var res = _curationService.AddOrUpdateJobPlacement(dto, GetCurrentAdminId(), "ADMIN_MANUAL");
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index), new { tab = "jobs" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateJobPlacement(int id, int priority, DateTime? endAt, string badgeText, string badgeColor, bool isActive = true)
        {
            var res = _curationService.UpdateJobPlacementPriority(id, priority, endAt, badgeText, badgeColor, isActive);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index), new { tab = "jobs" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("CURATION.MANAGE")]
        public ActionResult DeleteJobPlacement(int id)
        {
            var res = _curationService.DeleteJobPlacement(id);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index), new { tab = "jobs" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCompanyPlacement(CreateCompanyPlacementDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu đề xuất doanh nghiệp không hợp lệ.";
                return RedirectToAction(nameof(Index), new { tab = "companies" });
            }

            var res = _curationService.AddOrUpdateCompanyPlacement(dto, GetCurrentAdminId(), "ADMIN_MANUAL");
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index), new { tab = "companies" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCompanyPlacement(int id, int priority, DateTime? endAt, string badgeText, bool isActive = true)
        {
            var res = _curationService.UpdateCompanyPlacementPriority(id, priority, endAt, badgeText, isActive);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index), new { tab = "companies" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("CURATION.MANAGE")]
        public ActionResult DeleteCompanyPlacement(int id)
        {
            var res = _curationService.DeleteCompanyPlacement(id);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index), new { tab = "companies" });
        }

        private int GetCurrentAdminId()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idStr, out int id) ? id : 0;
        }

        private static void ApplyJobBadgePreset(CreateJobPlacementDto dto, string badgePreset)
        {
            if (string.IsNullOrWhiteSpace(badgePreset))
            {
                dto.BadgeText = null;
                dto.BadgeColor = "rose";
                return;
            }

            var parts = badgePreset.Split('|');
            dto.BadgeText = parts[0].Trim();
            dto.BadgeColor = parts.Length > 1 ? parts[1].Trim() : "rose";
        }
    }
}
