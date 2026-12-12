using System.Threading.Tasks;

namespace RMS.Core.Interfaces
{
    public interface IRealtimeNotifier
    {
        Task NotifyUserAsync(int userId, object payload);
        Task NotifyCompanyAsync(int companyId, object payload);
    }
}
