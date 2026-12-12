using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;

namespace RMS.Web.Areas.Employer.Controllers
{
        [Authorize(Roles = "EMPLOYER,Employer")]
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<ActionResult> Recent(int take = 15)
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return new HttpUnauthorizedResult();

            var summary = await _notificationService.GetUserNotificationsAsync(userId, take);
            return Json(new
            {
                success = true,
                unreadCount = summary.UnreadCount,
                items = summary.Items
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public async Task<ActionResult> MarkRead(int id)
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return new HttpUnauthorizedResult();

            var ok = await _notificationService.MarkAsReadAsync(id, userId);
            var unreadCount = await _notificationService.GetUnreadCountAsync(userId);
            return Json(new { success = ok, unreadCount }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public async Task<ActionResult> MarkAllRead()
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return new HttpUnauthorizedResult();

            var updated = await _notificationService.MarkAllAsReadAsync(userId);
            return Json(new { success = true, updated, unreadCount = 0 }, JsonRequestBehavior.AllowGet);
        }

        private int GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdStr, out int userId) ? userId : 0;
        }
    }
}
