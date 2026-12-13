using System.Collections.Generic;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;

namespace RMS.BLL.Services
{
    public interface IStaffService
    {
        List<StaffListItemDto> GetAllStaff(string search = null);
        StaffDetailDto GetStaffDetail(int staffUserId);
        List<StaffInvitationItemDto> GetAllInvitations();
        InvitationDetailDto GetInvitationDetail(int invitationId);
        (bool Success, string Message) UpdateInvitationPermissions(int actorUserId, int invitationId, List<int> groupIds, List<int> permissionIds, List<int> delegatablePermissionIds);
        Task<(bool Success, string Message)> InviteStaffAsync(int inviterUserId, InviteStaffDto dto, string acceptBaseUrl);
        Task<(bool Success, string Message)> ResendInvitationAsync(int actorUserId, int invitationId, string acceptBaseUrl);
        (bool Success, string Message) RevokeInvitation(int actorUserId, int invitationId);
        InternalStaffInvitation GetValidInvitationByToken(string token);
        (bool Success, string Message) AcceptInvitation(string token, string fullName, string phone, string password);
        (bool Success, string Message) ToggleStaffStatus(int actorUserId, int staffUserId);
    }
}
