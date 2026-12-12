using System;
using System.Linq;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.Web.Helpers;

using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("JOB.VIEW")]
    public class JobApprovalController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public JobApprovalController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public ActionResult Index(string status = null, string search = null, int page = 1)
        {
            var jobs = _unitOfWork.Jobs.GetAll().Where(j => !j.IsDeleted).ToList();

            if (!string.IsNullOrEmpty(status))
            {
                jobs = jobs.Where(j => j.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id, c => c);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                jobs = jobs.Where(j => 
                    (j.Title != null && j.Title.ToLower().Contains(term)) ||
                    (companies.ContainsKey(j.CompanyId) && companies[j.CompanyId].CompanyName.ToLower().Contains(term))
                ).ToList();
            }

            jobs = jobs.OrderByDescending(j => j.CreatedAt).ToList();
            var (pagedJobs, pagination) = PaginationHelper.Paginate(jobs, page, 12, "indigo");

            ViewBag.Companies = companies;
            ViewBag.CurrentStatus = status;
            ViewBag.Search = search;
            ViewBag.TotalCount = jobs.Count;
            ViewBag.Pagination = pagination;

            return View(pagedJobs);
        }

        [HttpGet]
        public ActionResult Detail(int id)
        {
            var job = _unitOfWork.Jobs.GetById(id);
            if (job == null || job.IsDeleted)
            {
                TempData["Error"] = "Tin tuyển dụng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            var company = _unitOfWork.Companies.GetById(job.CompanyId);
            var catIds = _unitOfWork.JobCategories.GetAll().Where(jc => jc.JobId == id).Select(jc => jc.CategoryId).ToList();
            var catNames = _unitOfWork.Categories.GetAll().Where(c => catIds.Contains(c.Id)).Select(c => c.Name).ToList();

            ViewBag.Company = company;
            ViewBag.CategoryName = catNames.Any() ? string.Join(", ", catNames) : "Chưa phân loại";
            return View(job);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("JOB.MODERATE")]
        public ActionResult CloseJob(int id)
        {
            var job = _unitOfWork.Jobs.GetById(id);
            if (job == null || job.IsDeleted)
            {
                TempData["Error"] = "Tin tuyển dụng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            job.Status = "CLOSED";
            job.UpdatedAt = DateTime.Now;
            _unitOfWork.Jobs.Update(job);
            _unitOfWork.Complete();

            TempData["Success"] = $"Đã đóng tin tuyển dụng: {job.Title}";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("JOB.MODERATE")]
        public ActionResult BlockJob(int id)
        {
            var job = _unitOfWork.Jobs.GetById(id);
            if (job == null || job.IsDeleted)
            {
                TempData["Error"] = "Tin tuyển dụng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            job.Status = "BLOCKED";
            job.UpdatedAt = DateTime.Now;
            _unitOfWork.Jobs.Update(job);
            _unitOfWork.Complete();

            TempData["Success"] = $"Đã khóa vi phạm tin tuyển dụng: {job.Title}";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("JOB.MODERATE")]
        public ActionResult ReopenJob(int id)
        {
            var job = _unitOfWork.Jobs.GetById(id);
            if (job == null || job.IsDeleted)
            {
                TempData["Error"] = "Tin tuyển dụng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            job.Status = "PUBLISHED";
            if (job.Deadline < DateTime.Today)
            {
                job.Deadline = DateTime.Today.AddDays(15);
            }
            job.UpdatedAt = DateTime.Now;
            _unitOfWork.Jobs.Update(job);
            _unitOfWork.Complete();

            TempData["Success"] = $"Đã mở lại tin tuyển dụng: {job.Title}";
            return RedirectToAction(nameof(Index));
        }
    }
}
