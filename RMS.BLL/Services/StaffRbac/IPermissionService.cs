using System.Collections.Generic;
using RMS.BLL.DTOs;
using RMS.Core.Entities;

namespace RMS.BLL.Services
{
    public interface IPermissionService
    {
        EffectivePermissionSetDto GetEffectivePermissions(int userId);
        bool HasPermission(int userId, string permissionCode);
        List<Permission> GetAllPermissions();
        List<PermissionGroupDto> GetAllGroups();
        PermissionGroupDto GetGroupDetail(int groupId);
        (bool Success, string Message, int GroupId) SaveGroup(int actorUserId, SavePermissionGroupDto dto);
        (bool Success, string Message) AssignStaffGroups(int actorUserId, int staffUserId, List<int> groupIds);
        (bool Success, string Message) SaveStaffPermissions(int actorUserId, int staffUserId, List<int> groupIds, List<int> directPermissionIds, List<int> delegatablePermissionIds);
        (bool Success, string Message) GrantDirectPermission(int actorUserId, int staffUserId, int permissionId, bool canDelegate, int? durationDays);
        (bool Success, string Message) ToggleDirectPermissionDelegate(int actorUserId, int directPermissionId);
        (bool Success, string Message) RevokeDirectPermission(int actorUserId, int directPermissionId);

        // Delegation
        List<DelegationItemDto> GetMyDelegations(int delegatorUserId);
        (bool Success, string Message) DelegatePermission(int delegatorUserId, int targetStaffUserId, int permissionId, int? durationDays);
        (bool Success, string Message) RevokeDelegation(int actorUserId, int delegationId);

        // Permission Requests
        List<PermissionRequestItemDto> GetPermissionRequests(int? requesterUserId = null);
        List<PermissionRequestBatchDto> GetPermissionRequestBatches(int? requesterUserId = null);
        PermissionRequestBatchDto GetPermissionRequestBatchDetail(int anchorRequestId);
        (bool Success, string Message) SubmitPermissionRequest(int requesterUserId, int permissionId, string reason, bool requestCanDelegate, int? requestedDays);
        (bool Success, string Message) SubmitPermissionRequestBatch(int requesterUserId, List<int> permissionIds, List<int> delegatablePermissionIds, string reason, int? requestedDays);
        (bool Success, string Message) ReviewPermissionRequest(int reviewerUserId, int requestId, bool approve, bool grantCanDelegate, int? grantDays, string reviewNote);
        (bool Success, string Message) ReviewPermissionRequestBatch(int reviewerUserId, int anchorRequestId, List<int> approvedItemIds, List<int> grantDelegateItemIds, int? grantDays, string reviewNote);
    }
}
