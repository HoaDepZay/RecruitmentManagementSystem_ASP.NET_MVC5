using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Controllers
{
    [Authorize(Roles = "CANDIDATE,Candidate")]
    public class CandidateProfileController : Controller
    {
        private readonly ICandidateService _candidateService;
        private readonly IUnitOfWork _unitOfWork;

        public CandidateProfileController(ICandidateService candidateService, IUnitOfWork unitOfWork)
        {
            _candidateService = candidateService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public ActionResult Index()
        {
            return Redirect("/Candidate/Profile");
        }

        [HttpGet]
        public ActionResult Edit()
        {
            return Redirect("/Candidate/Profile");
        }

        [HttpPost]
        public async Task<ActionResult> UpdateJobSearchStatus(bool status)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId) || userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập." }, JsonRequestBehavior.AllowGet);
            }

            var profile = await _candidateService.GetCandidateByUserIdAsync(userId);
            if (profile == null)
            {
                return Json(new { success = false, message = "Không tìm thấy hồ sơ." }, JsonRequestBehavior.AllowGet);
            }

            var result = await _candidateService.UpdateJobSearchStatusAsync(profile.Id, status);
            return Json(new { success = result.Success, message = result.Message, data = result.Data }, JsonRequestBehavior.AllowGet);
        }
    }
}
