using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;

namespace RMS.Web.Controllers
{
    public class CandidateController : Controller
    {
        private readonly IApplicationService _applicationService;

        public CandidateController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ApplyJob(ApplyJobDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để ứng tuyển." }, JsonRequestBehavior.AllowGet);
            }

            var result = await _applicationService.ApplyJobAsync(dto, userId);
            return Json(new { success = result.Success, message = result.Message }, JsonRequestBehavior.AllowGet);
        }
    }
}