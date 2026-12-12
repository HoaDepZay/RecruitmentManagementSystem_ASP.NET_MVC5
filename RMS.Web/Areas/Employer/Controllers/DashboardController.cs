using System;
using System.Linq;
using System.Security.Claims;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Employer.Controllers
{
        [Authorize(Roles = "EMPLOYER,Employer")]
    public class DashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public ActionResult Index()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(userIdStr, out int userId);

            int companyId = 0;
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;
            if (!int.TryParse(companyIdClaim, out companyId) || companyId == 0)
            {
                var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
                if (membership != null) companyId = membership.CompanyId;
            }

            var company = companyId > 0 ? _unitOfWork.Companies.GetById(companyId) : null;
            var companyJobs = companyId > 0
                ? _unitOfWork.Jobs.GetAll().Where(j => j.CompanyId == companyId && !j.IsDeleted).ToList()
                : new System.Collections.Generic.List<RMS.Core.Entities.Job>();

            var jobIds = companyJobs.Select(j => j.Id).ToHashSet();
            var companyApps = jobIds.Count > 0
                ? _unitOfWork.Applications.GetAll().Where(a => !a.IsDeleted && jobIds.Contains(a.JobId)).ToList()
                : new System.Collections.Generic.List<RMS.Core.Entities.Application>();

            var startOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            ViewBag.Company = company;
            ViewBag.ActiveJobsCount = companyJobs.Count(j => j.Status == "PUBLISHED" && j.Deadline >= DateTime.Today);
            ViewBag.MonthlyAppsCount = companyApps.Count(a => a.AppliedAt >= startOfMonth);
            ViewBag.InterviewCount = companyApps.Count(a => a.Status == "INTERVIEW");
            ViewBag.PendingAppsCount = companyApps.Count(a => a.Status == "PENDING");

            ViewBag.RecentJobs = companyJobs.OrderByDescending(j => j.CreatedAt).Take(5).ToList();

            var candidatesDict = _unitOfWork.Candidates.GetAll()
                .Where(c => !c.IsDeleted)
                .ToDictionary(c => c.Id, c => c.FullName);
            var jobsDict = companyJobs.ToDictionary(j => j.Id, j => j.Title);

            ViewBag.RecentApplications = companyApps
                .OrderByDescending(a => a.AppliedAt)
                .Take(5)
                .Select(a => new RMS.Web.Areas.Employer.ViewModels.EmployerRecentApplicationItem
                {
                    Id = a.Id,
                    JobId = a.JobId,
                    JobTitle = jobsDict.ContainsKey(a.JobId) ? jobsDict[a.JobId] : "Tin tuyển dụng",
                    CandidateName = candidatesDict.ContainsKey(a.CandidateId) ? candidatesDict[a.CandidateId] : "Ứng viên",
                    Status = a.Status,
                    AppliedAt = a.AppliedAt
                })
                .ToList();

            return View();
        }
    }
}
