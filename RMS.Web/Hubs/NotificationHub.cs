using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Mvc;
using Microsoft.AspNet.SignalR;
using RMS.Core.Interfaces;

namespace RMS.Web.Hubs
{
    public class NotificationHub : Hub
    {
        private readonly IUnitOfWork _unitOfWork;

        public NotificationHub()
        {
            _unitOfWork = DependencyResolver.Current.GetService<IUnitOfWork>();
        }

        public override async Task OnConnected()
        {
            var principal = Context.User as ClaimsPrincipal;
            var userIdStr = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId) && userId > 0)
            {
                await Groups.Add(Context.ConnectionId, $"user_{userId}");

                var membership = _unitOfWork.CompanyMembers.GetAll()
                    .FirstOrDefault(m => m.UserId == userId);

                if (membership != null && membership.CompanyId > 0)
                {
                    await Groups.Add(Context.ConnectionId, $"company_{membership.CompanyId}");
                }
            }

            await base.OnConnected();
        }

        public void SendNotificationToUser(string userId, string message)
        {
            if (int.TryParse(userId, out int parsedId) && parsedId > 0)
            {
                Clients.Group($"user_{parsedId}").ReceiveNotification(new
                {
                    title = "Thông báo mới",
                    content = message,
                    timeAgo = "Vừa xong"
                });
            }
        }

        public void BroadcastNotification(string message)
        {
            Clients.All.ReceiveBroadcast(message);
        }
    }
}
