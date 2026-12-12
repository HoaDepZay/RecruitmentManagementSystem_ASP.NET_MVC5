
using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Web.Helpers;

using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("CATEGORY.MANAGE")]
    public class SubCategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public SubCategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public ActionResult Index(int? categoryId = null, string search = null, int page = 1)
        {
            return RedirectToAction("Index", "Category", new { area = "Admin", tab = "subcategories", categoryId, search, page });
        }

        [HttpGet]
        public ActionResult Create(int? categoryId = null)
        {
            ViewBag.Categories = _categoryService.GetAllCategories();
            return View(new SaveSubCategoryDto { CategoryId = categoryId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SaveSubCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _categoryService.GetAllCategories();
                return View(dto);
            }

            var res = _categoryService.CreateSubCategory(dto);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                ViewBag.Categories = _categoryService.GetAllCategories();
                return View(dto);
            }

            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Index), new { categoryId = dto.CategoryId });
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var dto = _categoryService.GetSubCategoryById(id);
            if (dto == null)
            {
                TempData["Error"] = "Không tìm thấy Sub-category.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = _categoryService.GetAllCategories();
            return View("Create", dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SaveSubCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _categoryService.GetAllCategories();
                return View("Create", dto);
            }

            var res = _categoryService.UpdateSubCategory(dto);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                ViewBag.Categories = _categoryService.GetAllCategories();
                return View("Create", dto);
            }

            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Index), new { categoryId = dto.CategoryId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var res = _categoryService.DeleteSubCategory(id);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index));
        }
    }
}
