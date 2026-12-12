using System;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Mvc;
using Microsoft.AspNet.SignalR;
using RMS.BLL.DTOs;
using RMS.BLL.Services;

namespace RMS.Web.Hubs
{
    [Microsoft.AspNet.SignalR.Authorize(Roles = "ADMIN,Admin")]
    public class AiChatHub : Hub
    {
        private readonly IAiAssistantService _aiService;
        private readonly IPermissionService _permissionService;

        public AiChatHub()
        {
            _aiService = DependencyResolver.Current.GetService<IAiAssistantService>();
            _permissionService = DependencyResolver.Current.GetService<IPermissionService>();
        }

        public async Task SendPrompt(int? conversationId, string message)
        {
            var principal = Context.User as ClaimsPrincipal;
            var idStr = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idStr, out int userId) || userId <= 0 || !_permissionService.HasPermission(userId, "AI.ASSISTANT_USE"))
            {
                Clients.Caller.ReceiveError("Bạn không có quyền sử dụng Trợ lý AI.");
                return;
            }

            var result = await _aiService.SendMessageAsync(
                userId,
                new AiChatRequestDto { ConversationId = conversationId, Message = message },
                status =>
                {
                    Clients.Caller.ReceiveStatus(status);
                    return Task.CompletedTask;
                });

            if (result.Success && !string.IsNullOrEmpty(result.Reply))
            {
                const int chunkSize = 32;
                for (int i = 0; i < result.Reply.Length; i += chunkSize)
                {
                    var chunk = result.Reply.Substring(i, Math.Min(chunkSize, result.Reply.Length - i));
                    Clients.Caller.ReceiveChunk(chunk);
                    await Task.Delay(12);
                }
            }

            Clients.Caller.ReceiveDone(result);
        }
    }
}
