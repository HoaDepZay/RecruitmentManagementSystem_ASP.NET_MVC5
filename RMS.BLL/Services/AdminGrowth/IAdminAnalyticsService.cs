using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface IAdminAnalyticsService
    {
        Task<AdminDashboardAnalyticsDto> GetDashboardAnalyticsAsync(int filterDays = 30);
    }
}
