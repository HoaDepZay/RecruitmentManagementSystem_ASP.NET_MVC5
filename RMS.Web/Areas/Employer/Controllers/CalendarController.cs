using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Core.Interfaces;
using RMS.Web.Areas.Employer.ViewModels;

namespace RMS.Web.Areas.Employer.Controllers
{
        [Authorize(Roles = "EMPLOYER,Employer")]
    public sealed class CalendarController : Controller
    {
        private readonly IApplicationService _applicationService;
        private readonly IUnitOfWork _unitOfWork;

        public CalendarController(IApplicationService applicationService, IUnitOfWork unitOfWork)
        {
            _applicationService = applicationService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var companyId = GetCurrentCompanyId();
            if (companyId == 0)
            {
                ViewBag.Error = "Tài khoản chưa được liên kết với doanh nghiệp.";
                return View(new InterviewCalendarViewModel());
            }

            var company = _unitOfWork.Companies.GetById(companyId);
            var invitations = await _applicationService.GetEmployerInterviewCalendarAsync(companyId);
            var viewModel = new InterviewCalendarViewModel
            {
                CompanyName = company?.CompanyName,
                Events = invitations
                    .Where(invitation => invitation.StartsAt.HasValue)
                    .Select(invitation => new RMS.Web.ViewModels.CalendarEventViewModel
                    {
                        Id = invitation.ApplicationId.ToString(),
                        Title = invitation.CandidateName,
                        Subtitle = invitation.JobTitle,
                        Description = BuildEventDescription(invitation.InterviewType, invitation.InterviewLocation, invitation.Note),
                        Category = invitation.InterviewType,
                        Url = Url.Action("CandidateDetail", "Application", new { area = "Employer", id = invitation.ApplicationId }),
                        StartsAt = invitation.StartsAt.Value
                    })
                    .OrderBy(item => item.StartsAt)
                    .ToList(),
                UnscheduledEvents = invitations.Where(invitation => !invitation.StartsAt.HasValue).ToList()
            };

            return View(viewModel);
        }

        private int GetCurrentCompanyId()
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdValue, out var userId)) return 0;

            return _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(member => member.UserId == userId)?.CompanyId ?? 0;
        }

        private static string BuildEventDescription(string interviewType, string location, string note)
        {
            var details = new[]
            {
                interviewType,
                string.IsNullOrWhiteSpace(location) ? null : location,
                string.IsNullOrWhiteSpace(note) || note == "Chưa được cung cấp" ? null : note
            };

            return string.Join(" · ", details.Where(value => !string.IsNullOrWhiteSpace(value)));
        }
    }
}
