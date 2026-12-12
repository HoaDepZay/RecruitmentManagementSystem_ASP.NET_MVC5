using System;
using System.Collections.Generic;

namespace RMS.BLL.DTOs
{
    public class EffectivePermissionDetailDto
    {
        public int PermissionId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string ModuleGroup { get; set; }
        public bool CanDelegate { get; set; }
        public string SourceSummary { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    public class EffectivePermissionSetDto
    {
        public bool IsSuperAdmin { get; set; }
        public HashSet<string> AllowedCodes { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> DelegatableCodes { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public List<EffectivePermissionDetailDto> Details { get; set; } = new List<EffectivePermissionDetailDto>();
    }

    public class StaffListItemDto
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string DepartmentNote { get; set; }
        public string Status { get; set; }
        public bool IsSuperAdmin { get; set; }
        public DateTime JoinedAt { get; set; }
        public List<string> GroupNames { get; set; } = new List<string>();
        public int DirectPermissionCount { get; set; }
    }

    public class StaffDirectPermissionItemDto
    {
        public int Id { get; set; }
        public int PermissionId { get; set; }
        public string PermissionCode { get; set; }
        public string PermissionName { get; set; }
        public string ModuleGroup { get; set; }
        public bool CanDelegate { get; set; }
        public string SourceType { get; set; }
        public string GrantedByEmail { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class StaffDetailDto
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string DepartmentNote { get; set; }
        public string Status { get; set; }
        public bool IsSuperAdmin { get; set; }
        public DateTime JoinedAt { get; set; }
        public List<int> AssignedGroupIds { get; set; } = new List<int>();
        public List<string> AssignedGroupNames { get; set; } = new List<string>();
        public List<StaffDirectPermissionItemDto> DirectPermissions { get; set; } = new List<StaffDirectPermissionItemDto>();
        public EffectivePermissionSetDto EffectivePermissions { get; set; } = new EffectivePermissionSetDto();
    }

    public class InviteStaffDto
    {
        public string Email { get; set; }
        public string FullName { get; set; }
        public string DepartmentNote { get; set; }
        public List<int> GroupIds { get; set; } = new List<int>();
        public List<int> PermissionIds { get; set; } = new List<int>();
        public List<int> DelegatablePermissionIds { get; set; } = new List<int>();
    }

    public class InitialPermissionConfigDto
    {
        public int PermissionId { get; set; }
        public bool CanDelegate { get; set; }
    }

    public class StaffInvitationItemDto
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string DepartmentNote { get; set; }
        public string Status { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string InvitedByEmail { get; set; }
        public int? AcceptedUserId { get; set; }
    }

    public class InvitationDetailDto : StaffInvitationItemDto
    {
        public List<int> GroupIds { get; set; } = new List<int>();
        public List<InitialPermissionConfigDto> InitialPermissions { get; set; } = new List<InitialPermissionConfigDto>();
    }

    public class PermissionGroupItemViewDto
    {
        public int PermissionId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string ModuleGroup { get; set; }
        public bool CanDelegate { get; set; }
    }

    public class PermissionGroupDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsSystemDefault { get; set; }
        public bool IsActive { get; set; }
        public int MemberCount { get; set; }
        public List<PermissionGroupItemViewDto> Items { get; set; } = new List<PermissionGroupItemViewDto>();
    }

    public class SavePermissionGroupDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; } = true;
        public List<int> PermissionIds { get; set; } = new List<int>();
        public List<int> DelegatablePermissionIds { get; set; } = new List<int>();
    }

    public class PermissionRequestItemDto
    {
        public int Id { get; set; }
        public string BatchCode { get; set; }
        public int RequesterUserId { get; set; }
        public string RequesterName { get; set; }
        public string RequesterEmail { get; set; }
        public int PermissionId { get; set; }
        public string ModuleGroup { get; set; }
        public string PermissionCode { get; set; }
        public string PermissionName { get; set; }
        public string RequestReason { get; set; }
        public bool RequestCanDelegate { get; set; }
        public int? RequestedDays { get; set; }
        public string Status { get; set; }
        public string ReviewNote { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PermissionRequestBatchDto
    {
        public int Id { get; set; }
        public string BatchCode { get; set; }
        public int RequesterUserId { get; set; }
        public string RequesterName { get; set; }
        public string RequesterEmail { get; set; }
        public string RequestReason { get; set; }
        public int? RequestedDays { get; set; }
        public string OverallStatus { get; set; } // PENDING, APPROVED, PARTIAL, REJECTED
        public int TotalCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
        public int PendingCount { get; set; }
        public string ReviewNote { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<PermissionRequestItemDto> Items { get; set; } = new List<PermissionRequestItemDto>();
    }

    public class DelegationItemDto
    {
        public int Id { get; set; }
        public int TargetUserId { get; set; }
        public string TargetName { get; set; }
        public string TargetEmail { get; set; }
        public int PermissionId { get; set; }
        public string PermissionCode { get; set; }
        public string PermissionName { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
