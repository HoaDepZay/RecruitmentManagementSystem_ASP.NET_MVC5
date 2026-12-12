using System;
using System.Linq;
using System.Security.Claims;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Employer.Controllers
{
        [Authorize(Roles = "EMPLOYER,Employer")]
    public class SubscriptionController : Controller
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly IUnitOfWork _unitOfWork;

        public SubscriptionController(ISubscriptionService subscriptionService, IUnitOfWork unitOfWork)
        {
            _subscriptionService = subscriptionService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public ActionResult Index()
        {
            var companyId = GetCurrentCompanyId();
            if (companyId == 0)
            {
                ViewBag.Error = "Tài khoản của bạn chưa liên kết với doanh nghiệp nào.";
                return View();
            }

            ViewBag.ActiveSubscription = _subscriptionService.GetActiveSubscription(companyId);
            ViewBag.Plans = _subscriptionService.GetAllPlans(includeInactive: false);
            ViewBag.Transactions = _subscriptionService.GetTransactions(companyId);
            ViewBag.BoostLogs = _subscriptionService.GetCompanyBoostLogs(companyId);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RequestUpgrade(int planId, string transactionCode = null)
        {
            var companyId = GetCurrentCompanyId();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin doanh nghiệp.";
                return RedirectToAction(nameof(Index));
            }

            var res = _subscriptionService.RequestUpgradeSubscription(companyId, planId, null, transactionCode);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index));
        }

        private int GetCurrentCompanyId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return 0;

            var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
            return member?.CompanyId ?? 0;
        }
    }
}
