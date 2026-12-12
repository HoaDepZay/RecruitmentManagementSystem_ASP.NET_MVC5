using System.Collections.Generic;
using RMS.BLL.DTOs;
using RMS.Core.Entities;

namespace RMS.Web.ViewModels
{
    public class PermissionMatrixItem
    {
        public string Key { get; set; } = "";
        public string ModuleGroup { get; set; } = "";
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
    }

    public class PermissionMatrixGroup
    {
        public string Key { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public List<PermissionMatrixGroupMember> Items { get; set; } = new();
    }

    public class PermissionMatrixGroupMember
    {
        public string Key { get; set; } = "";
        public bool CanDelegate { get; set; }
    }

    public class PermissionMatrixViewModel
    {
        // Legacy int-keyed inputs (Staff Invite / Detail / PermissionRequest)
        public List<Permission> Permissions { get; set; } = new();
        public List<PermissionGroupDto> Groups { get; set; } = new();
        public List<int> SelectedGroupIds { get; set; } = new();
        public HashSet<int> DirectPermissionIds { get; set; } = new();
        public HashSet<int> DirectDelegateIds { get; set; } = new();

        // Unified string-keyed inputs (used by AI Settings or any custom module)
        public List<PermissionMatrixItem> CustomItems { get; set; } = new();
        public List<PermissionMatrixGroup> CustomGroups { get; set; } = new();
        public List<string> SelectedGroupKeys { get; set; } = new();
        public HashSet<string> DirectPermissionKeys { get; set; } = new();
        public HashSet<string> DirectDelegateKeys { get; set; } = new();

        public HashSet<int> LockedPermissionIds { get; set; } = new();
        public HashSet<int> LockedDelegateIds { get; set; } = new();
        public HashSet<string> LockedPermissionKeys { get; set; } = new();
        public HashSet<string> LockedDelegateKeys { get; set; } = new();
        public string LockedBadgeText { get; set; } = "Đã có";

        public bool ShowGroups { get; set; } = true;
        public bool ShowDelegateColumn { get; set; } = true;
        public bool EnableSearch { get; set; } = true;

        public string GroupSectionTitle { get; set; } = "1. Nhóm quyền";
        public string PermissionSectionTitle { get; set; } = "2. Quyền lẻ bổ sung & Quyền Ủy quyền";
        public string PermissionSectionHint { get; set; } = "Các quyền thuộc nhóm đã chọn sẽ tự động đánh dấu. Tick thêm hoặc bỏ tick để điều chỉnh quyền lẻ.";
        public string ActionColumnTitle { get; set; } = "Cấp quyền";
        public string DelegateColumnTitle { get; set; } = "Cho phép ủy quyền (CanDelegate)";

        public string GroupInputName { get; set; } = "groupIds";
        public string PermissionInputName { get; set; } = "permissionIds";
        public string DelegateInputName { get; set; } = "delegatablePermissionIds";
    }
}
