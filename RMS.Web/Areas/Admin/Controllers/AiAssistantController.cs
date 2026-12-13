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

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("AI.ASSISTANT_USE")]
    public class AiAssistantController : Controller
    {
        private readonly IAiAssistantService _aiService;

        public AiAssistantController(IAiAssistantService aiService)
        {
            _aiService = aiService;
        }

        private int GetUserId()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idStr, out int id) ? id : 0;
        }

        [HttpGet]
        public ActionResult Index(int? conversationId = null)
        {
            var userId = GetUserId();
            var conversations = _aiService.GetUserConversations(userId);
            int? activeId = conversationId ?? conversations.FirstOrDefault()?.Id;
            var messages = activeId.HasValue
                ? _aiService.GetConversationMessages(userId, activeId.Value)
                : new List<AiMessageItemDto>();

            ViewBag.Conversations = conversations;
            ViewBag.ActiveConversationId = activeId;
            ViewBag.Messages = messages;
            ViewBag.Quota = _aiService.GetQuotaStatus(userId);
            ViewBag.MyAiPermissions = _aiService.GetMyAiPermissionToggles(userId);

            return View();
        }

        [HttpGet]
        public ActionResult Messages(int conversationId)
        {
            var userId = GetUserId();
            var msgs = _aiService.GetConversationMessages(userId, conversationId);
            return Json(new { success = true, messages = msgs }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SendMessage(AiChatRequestDto request)
        {
            var userId = GetUserId();
            var result = await _aiService.SendMessageAsync(userId, request);
            return Json(new
            {
                success = result.Success,
                conversationId = result.ConversationId,
                reply = result.Reply,
                errorMessage = result.ErrorMessage,
                toolsCalled = result.ToolsCalled,
                quota = result.Quota == null ? null : new
                {
                    usedMessagesToday = result.Quota.UsedMessagesToday,
                    effectiveDailyMessages = result.Quota.EffectiveDailyMessages,
                    usedTokensToday = result.Quota.UsedTokensToday,
                    effectiveDailyTokens = result.Quota.EffectiveDailyTokens
                }
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ArchiveConversation(int conversationId)
        {
            var userId = GetUserId();
            var ok = _aiService.ArchiveConversation(userId, conversationId);
            return Json(new { success = ok }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateMyAiPermissions(List<string> enabledPermissions)
        {
            var userId = GetUserId();
            var allMy = _aiService.GetMyAiPermissionToggles(userId).Select(p => p.PermissionCode).ToList();
            var enabledSet = (enabledPermissions ?? new List<string>()).ToHashSet(System.StringComparer.OrdinalIgnoreCase);
            var revoked = allMy.Where(code => !enabledSet.Contains(code)).ToList();

            var (success, message) = _aiService.UpdateMyRevokedAiPermissions(userId, revoked);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [RequirePermission("AI.SETTINGS_MANAGE")]
        public ActionResult Settings()
        {
            ViewBag.StaffQuotas = _aiService.GetStaffQuotas();
            ViewBag.UsageLogs = _aiService.GetRecentUsageLogs(50);
            ViewBag.AiControllablePermissions = _aiService.GetAllAiControllablePermissions();
            return View(_aiService.GetSettings());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("AI.SETTINGS_MANAGE")]
        public ActionResult Settings(AiSettingDto dto, List<string> allowedModuleGroups, List<string> allowedPermissions)
        {
            dto.AllowedModuleGroupsCsv = allowedModuleGroups != null
                ? string.Join(",", allowedModuleGroups.Select(x => x.Trim().ToUpperInvariant()).Where(x => !string.IsNullOrEmpty(x)).Distinct())
                : "";
            dto.AllowedPermissionsCsv = allowedPermissions != null
                ? string.Join(",", allowedPermissions.Select(x => x.Trim().ToUpperInvariant()).Where(x => !string.IsNullOrEmpty(x)).Distinct())
                : "";
            var (success, message) = _aiService.UpdateSettings(dto, GetUserId());
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Settings));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("AI.SETTINGS_MANAGE")]
        public ActionResult UpdateStaffQuota(int targetUserId, int? customDailyTokenLimit, int? customDailyMessageLimit, int addBonusTokens = 0, int addBonusMessages = 0)
        {
            var (success, message) = _aiService.UpdateStaffQuota(targetUserId, customDailyTokenLimit, customDailyMessageLimit, addBonusTokens, addBonusMessages, GetUserId());
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Settings));
        }
    }
}
