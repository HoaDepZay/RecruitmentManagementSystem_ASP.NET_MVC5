using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;

namespace RMS.Web.Areas.Employer.Controllers
{
        [Authorize(Roles = "EMPLOYER,Employer")]
    public class EmployerController : Controller
    {
        private readonly ICompanyService _companyService;
        private readonly IApplicationService _applicationService;

        public EmployerController(ICompanyService companyService, IApplicationService applicationService)
        {
            _companyService = companyService;
            _applicationService = applicationService;
        }

        [HttpGet]
        public ActionResult CreateJob()
        {
            return RedirectToAction("Create", "Job");
        }

        [HttpPost]
        public async Task<ActionResult> ChangeApplicationStatus(int applicationId, string status, string note = "")
        {
            var companyIdStr = User.FindFirst("CompanyId")?.Value;
            int.TryParse(companyIdStr, out int companyId);
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(userIdStr, out int userId);

            var dto = new UpdateApplicationStatusDto
            {
                ApplicationId = applicationId,
                NewStatus = status,
                Note = note,
                SendEmail = true
            };

            var result = await _applicationService.UpdateApplicationStatusAsync(dto, companyId, userId);
            return Json(new { success = result.Success, message = result.Message }, JsonRequestBehavior.AllowGet);
        }
    }
}