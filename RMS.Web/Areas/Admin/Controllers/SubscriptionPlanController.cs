
using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;

using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("PLAN.MANAGE")]
    public class SubscriptionPlanController : Controller
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionPlanController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        [HttpGet]
        public ActionResult Index()
        {
            var plans = _subscriptionService.GetAllPlans(includeInactive: true);
            return View(plans);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(SaveSubscriptionPlanDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Thông tin gói dịch vụ không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var res = _subscriptionService.SavePlan(dto);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleActive(int id)
        {
            var res = _subscriptionService.TogglePlanActive(id);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index));
        }
    }
}
