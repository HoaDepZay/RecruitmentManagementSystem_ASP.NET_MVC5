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
using RMS.Web.Areas.Employer.ViewModels;

namespace RMS.Web.Areas.Employer.Controllers
{
        [Authorize(Roles = "EMPLOYER,Employer")]
    public class ApplicationController : Controller
    {
        private readonly IApplicationService _applicationService;
        private readonly IUnitOfWork _unitOfWork;

        public ApplicationController(IApplicationService applicationService, IUnitOfWork unitOfWork)
        {
            _applicationService = applicationService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public async Task<ActionResult> Index(int? jobId = null, string status = null, int page = 1)
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                ViewBag.Error = "Tài khoản chưa liên kết với doanh nghiệp.";
                return View(new List<JobApplicationItemDto>());
            }

            var jobs = _unitOfWork.Jobs.GetAll()
                .Where(j => j.CompanyId == companyId && !j.IsDeleted)
                .OrderByDescending(j => j.CreatedAt)
                .ToList();

            List<JobApplicationItemDto> applications = new List<JobApplicationItemDto>();

            if (jobId.HasValue && jobId.Value > 0)
            {
                applications = await _applicationService.GetJobApplicationsAsync(jobId.Value, companyId, status);
            }
            else
            {
                // Load across all jobs of company
                foreach (var j in jobs)
                {
                    var jApps = await _applicationService.GetJobApplicationsAsync(j.Id, companyId, status);
                    applications.AddRange(jApps);
                }
                applications = applications.OrderByDescending(a => a.AppliedAt).ToList();
            }

            ViewBag.Jobs = jobs;
            ViewBag.SelectedJobId = jobId;
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentRole = currentRole;

            // Counts for Kanban Board
            ViewBag.PendingCount = applications.Count(a => a.Status == "PENDING");
            ViewBag.ViewedCount = applications.Count(a => a.Status == "VIEWED");
            ViewBag.InterviewCount = applications.Count(a => a.Status == "INTERVIEW");
            ViewBag.OfferedCount = applications.Count(a => a.Status == "OFFERED");
            ViewBag.HiredCount = applications.Count(a => a.Status == "HIRED");
            ViewBag.RejectedCount = applications.Count(a => a.Status == "REJECTED");

            var (pagedApplications, pagination) = PaginationHelper.Paginate(applications, page, 12, "blue");
            ViewBag.Pagination = pagination;

            return View("Index", pagedApplications);
        }

        [HttpGet]
        public async Task<ActionResult> Detail(int id)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var detail = await _applicationService.GetApplicationDetailAsync(id, companyId, userId);
            if (detail == null) { Response.StatusCode = 404; return Json(new { message = "Không tìm thấy hồ sơ." }, JsonRequestBehavior.AllowGet); }

            return Json(new { success = true, data = detail }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<ActionResult> CandidateDetail(int id)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Tài khoản chưa liên kết với doanh nghiệp.";
                return RedirectToAction(nameof(Index));
            }

            // Trigger VIEWED transition if currently PENDING via GetApplicationDetailAsync
            var appDetail = await _applicationService.GetApplicationDetailAsync(id, companyId, userId);
            if (appDetail == null)
            {
                TempData["Error"] = "Không tìm thấy hồ sơ ứng tuyển hoặc bạn không có quyền truy cập.";
                return RedirectToAction(nameof(Index));
            }

            var application = _unitOfWork.Applications.GetById(id);
            var job = _unitOfWork.Jobs.GetById(application.JobId);
            var company = _unitOfWork.Companies.GetById(companyId);
            var candidate = _unitOfWork.Candidates.GetById(application.CandidateId);
            var user = candidate != null ? _unitOfWork.Users.GetById(candidate.UserId) : null;
            var appliedCv = _unitOfWork.CandidateCvs.GetById(application.CvId);
            var expectation = candidate != null
                ? _unitOfWork.CandidateCareerExpectations.GetAll().FirstOrDefault(ce => ce.CandidateId == candidate.Id)
                : null;

            string desiredLocName = null;
            if (expectation?.DesiredLocationId.HasValue == true)
            {
                desiredLocName = _unitOfWork.Locations.GetById(expectation.DesiredLocationId.Value)?.Name;
            }
            string desiredCatName = null;
            if (expectation?.DesiredCategoryId.HasValue == true)
            {
                desiredCatName = _unitOfWork.Categories.GetById(expectation.DesiredCategoryId.Value)?.Name;
            }

            var vm = new EmployerCandidateDetailViewModel
            {
                ApplicationId = application.Id,
                JobId = application.JobId,
                JobTitle = job?.Title ?? "Tin tuyển dụng",
                ApplicationStatus = application.Status,
                InterviewTime = _applicationService.GetApplicationInterviewTime(application.Id),
                LatestOffer = await _applicationService.GetLatestOfferForApplicationAsync(application.Id),
                AppliedAt = application.AppliedAt,
                CoverLetter = application.CoverLetter,
                EmployerNote = application.EmployerNote,
                CompanyAddress = company?.Address,

                AppliedCvId = application.CvId,
                AppliedCvName = appliedCv?.CvName ?? "CV đính kèm",
                AppliedCvUrl = appliedCv?.FileUrl,

                CandidateId = candidate?.Id ?? 0,
                FullName = candidate?.FullName ?? "Ứng viên",
                Email = user?.Email ?? "—",
                Phone = candidate?.Phone,
                AvatarUrl = candidate?.AvatarUrl,
                Headline = candidate?.Headline,
                JobSearchStatus = candidate?.JobSearchStatus ?? false,
                IsPublicProfile = candidate?.IsPublicProfile ?? false,

                DesiredSalaryMin = expectation?.DesiredSalaryMin,
                DesiredSalaryMax = expectation?.DesiredSalaryMax,
                DesiredJobType = expectation?.DesiredJobType,
                DesiredProvince = expectation?.DesiredProvince,
                DesiredWard = expectation?.DesiredWard,
                DesiredLocationName = desiredLocName,
                DesiredCategoryName = desiredCatName,
                CareerSummary = expectation?.Summary,

                Skills = candidate != null ? _unitOfWork.CandidateSkills.GetAll().Where(s => s.CandidateId == candidate.Id).ToList() : new List<CandidateSkill>(),
                Experiences = candidate != null ? _unitOfWork.CandidateExperiences.GetAll().Where(e => e.CandidateId == candidate.Id).OrderByDescending(e => e.StartDate).ToList() : new List<CandidateExperience>(),
                Educations = candidate != null ? _unitOfWork.CandidateEducations.GetAll().Where(e => e.CandidateId == candidate.Id).OrderByDescending(e => e.StartDate).ToList() : new List<CandidateEducation>(),
                AllCvs = candidate != null ? _unitOfWork.CandidateCvs.GetAll().Where(c => c.CandidateId == candidate.Id && !c.IsDeleted).OrderByDescending(c => c.IsDefault).ThenByDescending(c => c.CreatedAt).ToList() : new List<CandidateCv>()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateStatusFromDetail(UpdateApplicationStatusDto dto)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var result = await _applicationService.UpdateApplicationStatusAsync(dto, companyId, userId);
            if (result.Success) TempData["Success"] = result.Message;
            else TempData["Error"] = result.Message;

            return RedirectToAction(nameof(CandidateDetail), new { id = dto.ApplicationId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SendOffer(SendOfferDto dto, HttpPostedFileBase attachmentFile)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (dto == null || dto.ApplicationId <= 0)
            {
                TempData["Error"] = "Dữ liệu Offer không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            if (attachmentFile != null && attachmentFile.ContentLength > 0)
            {
                var ext = (System.IO.Path.GetExtension(attachmentFile.FileName) ?? "").ToLowerInvariant();
                if (ext != ".pdf" && ext != ".doc" && ext != ".docx")
                {
                    TempData["Error"] = "Tệp đính kèm Offer chỉ hỗ trợ định dạng .pdf, .doc hoặc .docx.";
                    return RedirectToAction(nameof(CandidateDetail), new { id = dto.ApplicationId });
                }
                if (attachmentFile.ContentLength > 10 * 1024 * 1024)
                {
                    TempData["Error"] = "Kích thước tệp đính kèm không được vượt quá 10MB.";
                    return RedirectToAction(nameof(CandidateDetail), new { id = dto.ApplicationId });
                }

                var storage = DependencyResolver.Current.GetService<IStorageService>();
                if (storage != null)
                {
                    dto.AttachmentUrl = await storage.UploadFileAsync(attachmentFile.InputStream, attachmentFile.FileName, attachmentFile.ContentType, "offers");
                    dto.AttachmentName = System.IO.Path.GetFileName(attachmentFile.FileName);
                }
            }

            var result = await _applicationService.SendStructuredOfferAsync(dto, companyId, userId);
            TempData[result.Success ? "Success" : "Error"] = result.Message;
            return RedirectToAction(nameof(CandidateDetail), new { id = dto.ApplicationId });
        }

        [HttpPost]
        public async Task<ActionResult> QuickUpdateStatus(int applicationId, string newStatus, string note = null)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var dto = new UpdateApplicationStatusDto
            {
                ApplicationId = applicationId,
                NewStatus = newStatus,
                Note = note,
                SendEmail = false
            };

            var result = await _applicationService.UpdateApplicationStatusAsync(dto, companyId, userId);
            return Json(new { success = result.Success, message = result.Message }, JsonRequestBehavior.AllowGet);
        }

        private (int userId, int companyId, string currentRole) GetUserCompanyContext()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return (0, 0, string.Empty);

            int companyId = 0;
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;
            if (!int.TryParse(companyIdClaim, out companyId) || companyId == 0)
            {
                var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
                if (membership != null) companyId = membership.CompanyId;
            }

            string currentRole = User.FindFirst("CompanyRole")?.Value;
            if (string.IsNullOrEmpty(currentRole))
            {
                var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
                if (membership != null) currentRole = membership.CompanyRole;
            }

            return (userId, companyId, currentRole);
        }
    }
}
