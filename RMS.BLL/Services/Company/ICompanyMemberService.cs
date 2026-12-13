using System.Collections.Generic;
using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface ICompanyMemberService
    {
        Task<List<CompanyMemberDto>> GetCompanyMembersAsync(int companyId, int currentUserId);
        Task<CompanyMemberResultDto> InviteOrAddMemberAsync(int companyId, InviteMemberDto dto, int requesterUserId);
        Task<CompanyMemberResultDto> UpdateMemberRoleAsync(int companyId, int memberUserId, string newRole, int requesterUserId);
        Task<CompanyMemberResultDto> UpdateMemberPermissionsAsync(int companyId, int memberUserId, List<string> groupKeys, List<string> permissionKeys, int requesterUserId);
        Task<CompanyMemberResultDto> RemoveMemberAsync(int companyId, int memberUserId, int requesterUserId);
        Task<CompanyMemberResultDto> LeaveCompanyAsync(int companyId, int userId);
        Task<string> GetUserRoleInCompanyAsync(int companyId, int userId);
    }
}
