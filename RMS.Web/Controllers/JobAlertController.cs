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
using RMS.Core.Interfaces;
using RMS.Web.ViewModels;

namespace RMS.Web.Controllers
{
    /// <summary>
    /// Controller quản lý Job Alerts (Thông báo việc làm tự động).
    /// Xử lý UC-C05.
    /// </summary>
    [Authorize(Roles = "CANDIDATE,Candidate")]
    public class JobAlertController : Controller
    {
        private readonly IJobAlertService _jobAlertService;
        private readonly IUnitOfWork _unitOfWork;

        public JobAlertController(IJobAlertService jobAlertService, IUnitOfWork unitOfWork)
        {
            _jobAlertService = jobAlertService;
            _unitOfWork = unitOfWork;
        }

        /// <summary>GET /JobAlert - Danh sách Job Alerts của ứng viên</summary>
        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            var alerts = await _jobAlertService.GetAlertsForCandidateAsync(candidateId);

            var viewModel = new JobAlertIndexViewModel
            {
                Alerts = alerts,
                ActiveAlertCount = alerts.Count(a => a.IsActive),
                MaxAlerts = 5
            };

            return View(viewModel);
        }

        /// <summary>GET /JobAlert/Matches/{id} - Danh sách việc làm đang mở khớp với alert.</summary>
        [HttpGet]
        public async Task<ActionResult> Matches(int id)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            var alert = (await _jobAlertService.GetAlertsForCandidateAsync(candidateId))
                .FirstOrDefault(a => a.Id == id);
            if (alert == null) return HttpNotFound();

            var jobs = await _jobAlertService.GetMatchingJobsForAlertAsync(id, candidateId);
            return View(new JobAlertMatchesViewModel { Alert = alert, Jobs = jobs });
        }

        /// <summary>GET /JobAlert/Create - Form tạo Job Alert mới</summary>
        [HttpGet]
        public ActionResult Create()
        {
            var viewModel = new CreateJobAlertViewModel
            {
                Categories = GetCategorySelectItems(),
                SubCategories = _unitOfWork.SubCategories.GetAll().OrderBy(s => s.CategoryId).ThenBy(s => s.Name).ToList(),
                Locations = GetLocationSelectItems()
            };

            return View(viewModel);
        }

        /// <summary>POST /JobAlert/Create - Lưu Job Alert mới</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CreateJobAlertViewModel model)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                model.Categories = GetCategorySelectItems();
                model.SubCategories = _unitOfWork.SubCategories.GetAll().OrderBy(s => s.CategoryId).ThenBy(s => s.Name).ToList();
                model.Locations = GetLocationSelectItems();
                return View(model);
            }

            var dto = new CreateJobAlertDto
            {
                AlertName = model.AlertName,
                Keywords = model.Keywords,
                CategoryId = model.CategoryId,
                SubCategoryId = model.SubCategoryId,
                LocationId = model.LocationId,
                SalaryMin = model.SalaryMin,
                SalaryMax = model.SalaryMax,
                JobType = model.JobType
            };

            var result = await _jobAlertService.CreateAlertAsync(candidateId, dto);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                model.Categories = GetCategorySelectItems();
                model.SubCategories = _unitOfWork.SubCategories.GetAll().OrderBy(s => s.CategoryId).ThenBy(s => s.Name).ToList();
                model.Locations = GetLocationSelectItems();
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("Index");
        }

        /// <summary>POST /JobAlert/Toggle/{id} - AJAX bật/tắt Job Alert</summary>
        [HttpPost]
        public async Task<ActionResult> Toggle(int id)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập." }, JsonRequestBehavior.AllowGet);
            }

            var result = await _jobAlertService.ToggleAlertAsync(id, candidateId);
            return Json(new { success = result.Success, message = result.Message, isActive = result.Data }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>POST /JobAlert/Delete/{id} - AJAX xóa Job Alert</summary>
        [HttpPost]
        public async Task<ActionResult> Delete(int id)
        {
            var candidateId = GetCurrentCandidateId();
            if (candidateId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập." }, JsonRequestBehavior.AllowGet);
            }

            var result = await _jobAlertService.DeleteAlertAsync(id, candidateId);
            return Json(new { success = result.Success, message = result.Message }, JsonRequestBehavior.AllowGet);
        }

        // Helpers
        private int GetCurrentCandidateId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId) || userId == 0) return 0;

            var candidate = _unitOfWork.Candidates.GetAll()
                .FirstOrDefault(c => c.UserId == userId && !c.IsDeleted);
            return candidate?.Id ?? 0;
        }

        private List<CategorySelectItem> GetCategorySelectItems()
        {
            return _unitOfWork.Categories.GetAll()
                .Select(c => new CategorySelectItem { Id = c.Id, Name = c.Name })
                .OrderBy(c => c.Name)
                .ToList();
        }

        private List<LocationSelectItem> GetLocationSelectItems()
        {
            return _unitOfWork.Locations.GetAll()
                .Select(l => new LocationSelectItem { Id = l.Id, Name = l.Name })
                .OrderBy(l => l.Name)
                .ToList();
        }
    }
}
