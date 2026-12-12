using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using RMS.Core.Interfaces;

namespace RMS.Web.Hubs
{
    public class SignalRRealtimeNotifier : IRealtimeNotifier
    {
        public Task NotifyUserAsync(int userId, object payload)
        {
            var hubContext = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();
            hubContext.Clients.Group($"user_{userId}").ReceiveNotification(payload);
            return Task.CompletedTask;
        }

        public Task NotifyCompanyAsync(int companyId, object payload)
        {
            var hubContext = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();
            hubContext.Clients.Group($"company_{companyId}").ReceiveNotification(payload);
            return Task.CompletedTask;
        }
    }
}
