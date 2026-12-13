using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface INotificationService
    {
        Task CreateUserNotificationAsync(int userId, string title, string content, string linkUrl = null);
        Task CreateCompanyNotificationAsync(int companyId, string title, string content, string linkUrl = null);
        Task<NotificationSummaryDto> GetUserNotificationsAsync(int userId, int take = 15);
        Task<int> GetUnreadCountAsync(int userId);
        Task<bool> MarkAsReadAsync(int notificationId, int userId);
        Task<int> MarkAllAsReadAsync(int userId);
    }
}
