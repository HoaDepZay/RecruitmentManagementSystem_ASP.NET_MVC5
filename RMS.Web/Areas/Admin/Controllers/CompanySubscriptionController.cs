using System;
using System.Linq;
using System.Security.Claims;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Core.Interfaces;
using RMS.Web.Helpers;

using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("SUBSCRIPTION.VIEW")]
    public class CompanySubscriptionController : Controller
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly IUnitOfWork _unitOfWork;

        public CompanySubscriptionController(ISubscriptionService subscriptionService, IUnitOfWork unitOfWork)
        {
            _subscriptionService = subscriptionService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public ActionResult Index(string tab = "subscriptions", string status = "", string search = "", int page = 1)
        {
            ViewBag.Tab = tab;
            ViewBag.CurrentStatus = status;
            ViewBag.Search = search;
            ViewBag.Summary = _subscriptionService.GetRevenueSummary();
            ViewBag.Plans = _subscriptionService.GetAllPlans(includeInactive: false);
            ViewBag.Companies = _unitOfWork.Companies.GetAll()
                .Where(c => !c.IsDeleted && c.Status == "APPROVED")
                .OrderBy(c => c.CompanyName)
                .ToList();

            if (string.Equals(tab, "transactions", StringComparison.OrdinalIgnoreCase))
            {
                var txns = _subscriptionService.GetTransactions(null, status);
                var (paged, pagination) = PaginationHelper.Paginate(txns, page, 12, "indigo");
                ViewBag.Transactions = paged;
                ViewBag.Pagination = pagination;
                ViewBag.Subscriptions = _subscriptionService.GetAllCompanySubscriptions();
            }
            else
            {
                var subs = _subscriptionService.GetAllCompanySubscriptions(status, search);
                var (paged, pagination) = PaginationHelper.Paginate(subs, page, 12, "indigo");
                ViewBag.Subscriptions = paged;
                ViewBag.Pagination = pagination;
                ViewBag.Transactions = _subscriptionService.GetTransactions(null, "PENDING");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("SUBSCRIPTION.MANAGE")]
        public ActionResult ApproveTransaction(int id, string note = null)
        {
            var res = _subscriptionService.ApproveTransaction(id, GetCurrentAdminId(), note);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "transactions" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("SUBSCRIPTION.MANAGE")]
        public ActionResult RejectTransaction(int id, string note = null)
        {
            var res = _subscriptionService.RejectTransaction(id, GetCurrentAdminId(), note);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "transactions" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("SUBSCRIPTION.MANAGE")]
        public ActionResult Grant(int companyId, int planId, int? customDays = null, int? bonusBoosts = null, string note = null)
        {
            var res = _subscriptionService.GrantSubscriptionToCompany(companyId, planId, GetCurrentAdminId(), customDays, bonusBoosts, note);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "subscriptions" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("SUBSCRIPTION.MANAGE")]
        public ActionResult Cancel(int id)
        {
            var res = _subscriptionService.CancelCompanySubscription(id, GetCurrentAdminId());
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "subscriptions" });
        }

        private int GetCurrentAdminId()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idStr, out int id) ? id : 0;
        }
    }
}
