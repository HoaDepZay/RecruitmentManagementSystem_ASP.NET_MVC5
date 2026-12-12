using System.Security.Claims;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Web.Helpers;
using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("REPORT.BLACKLIST_COMPANY")]
    public class BlacklistController : Controller
    {
        private readonly ITrustSafetyService _trustSafetyService;

        public BlacklistController(ITrustSafetyService trustSafetyService)
        {
            _trustSafetyService = trustSafetyService;
        }

        private int GetAdminUserId()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idStr, out int id) ? id : 0;
        }

        [HttpGet]
        public ActionResult Index(string type = "ALL", string q = "", int page = 1)
        {
            var items = _trustSafetyService.GetBlacklists(type, q);
            var (paged, pagination) = PaginationHelper.Paginate(items, page, 15, "indigo");
            ViewBag.Pagination = pagination;
            ViewBag.CurrentType = (type ?? "ALL").ToUpperInvariant();
            ViewBag.SearchQuery = q;
            return View(paged);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(string entityType, string entityValue, string reason)
        {
            var (success, message) = _trustSafetyService.AddBlacklist(entityType, entityValue, reason, GetAdminUserId());
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Toggle(int id)
        {
            var (success, message) = _trustSafetyService.ToggleBlacklist(id);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Index));
        }
    }
}
