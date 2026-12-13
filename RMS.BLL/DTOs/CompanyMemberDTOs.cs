using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json;

namespace RMS.BLL.DTOs
{
    public class EmployerPermissionItemDto
    {
        public string Key { get; set; } = "";
        public string ModuleGroup { get; set; } = "";
        public string Name { get; set; } = "";
    }

    public static class EmployerPermissionCatalog
    {
        public static readonly List<EmployerPermissionItemDto> All = new List<EmployerPermissionItemDto>
        {
            new EmployerPermissionItemDto { Key = "EMP_JOB.VIEW", ModuleGroup = "TUYỂN DỤNG", Name = "Xem danh sách tin tuyển dụng" },
            new EmployerPermissionItemDto { Key = "EMP_JOB.MANAGE", ModuleGroup = "TUYỂN DỤNG", Name = "Đăng tin, chỉnh sửa & đóng tin tuyển dụng" },
            new EmployerPermissionItemDto { Key = "EMP_APP.VIEW", ModuleGroup = "ỨNG VIÊN (ATS)", Name = "Xem hồ sơ & CV ứng viên" },
            new EmployerPermissionItemDto { Key = "EMP_APP.MANAGE", ModuleGroup = "ỨNG VIÊN (ATS)", Name = "Mời phỏng vấn, gửi Offer, nhận việc & từ chối" },
            new EmployerPermissionItemDto { Key = "EMP_CALENDAR.VIEW", ModuleGroup = "ỨNG VIÊN (ATS)", Name = "Xem lịch phỏng vấn" },
            new EmployerPermissionItemDto { Key = "EMP_COMPANY.MANAGE", ModuleGroup = "DOANH NGHIỆP", Name = "Cập nhật hồ sơ & thông tin công ty" },
            new EmployerPermissionItemDto { Key = "EMP_MEMBER.MANAGE", ModuleGroup = "DOANH NGHIỆP", Name = "Mời & phân quyền thành viên công ty" },
            new EmployerPermissionItemDto { Key = "EMP_SUBSCRIPTION.MANAGE", ModuleGroup = "DỊCH VỤ & KHÁC", Name = "Quản lý gói dịch vụ & đẩy Top" },
            new EmployerPermissionItemDto { Key = "EMP_PENALTY.VIEW", ModuleGroup = "DỊCH VỤ & KHÁC", Name = "Xem lịch sử xử phạt & gửi kháng cáo" }
        };

        public static readonly Dictionary<string, List<string>> RolePresets = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["ADMIN"] = All.Select(p => p.Key).ToList(),
            ["HR_MANAGER"] = new List<string> { "EMP_JOB.VIEW", "EMP_JOB.MANAGE", "EMP_APP.VIEW", "EMP_APP.MANAGE", "EMP_CALENDAR.VIEW", "EMP_PENALTY.VIEW" },
            ["HR_STAFF"] = new List<string> { "EMP_JOB.VIEW", "EMP_APP.VIEW", "EMP_CALENDAR.VIEW" }
        };

        public static List<string> Expand(IEnumerable<string> groupKeys, IEnumerable<string> permissionKeys)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (groupKeys != null)
            {
                foreach (var gk in groupKeys)
                {
                    if (!string.IsNullOrWhiteSpace(gk) && RolePresets.TryGetValue(gk.Trim(), out var items))
                        foreach (var it in items) set.Add(it);
                }
            }
            if (permissionKeys != null)
            {
                foreach (var pk in permissionKeys)
                {
                    if (!string.IsNullOrWhiteSpace(pk) && All.Any(a => a.Key.Equals(pk.Trim(), StringComparison.OrdinalIgnoreCase)))
                        set.Add(pk.Trim().ToUpperInvariant());
                }
            }
            return All.Where(a => set.Contains(a.Key)).Select(a => a.Key).ToList();
        }

        public static List<string> ResolvePermissions(string companyRole, string permissionsJson)
        {
            if (!string.IsNullOrWhiteSpace(permissionsJson))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<List<string>>(permissionsJson);
                    if (parsed != null && parsed.Any())
                        return Expand(null, parsed);
                }
                catch { }
            }
            return RolePresets.TryGetValue(companyRole ?? "HR_STAFF", out var preset)
                ? new List<string>(preset)
                : new List<string>(RolePresets["HR_STAFF"]);
        }

        public static string InferRole(List<string> permissions)
        {
            var set = new HashSet<string>(permissions ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
            if (set.Contains("EMP_MEMBER.MANAGE") || set.Contains("EMP_COMPANY.MANAGE")) return "ADMIN";
            if (set.Contains("EMP_JOB.MANAGE") || set.Contains("EMP_APP.MANAGE")) return "HR_MANAGER";
            return "HR_STAFF";
        }
    }

    public class CompanyMemberDto
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string CompanyRole { get; set; } // 'ADMIN', 'HR_MANAGER', 'HR_STAFF'
        public List<string> Permissions { get; set; } = new List<string>();
        public DateTime JoinedAt { get; set; }
        public bool IsSelf { get; set; }
        public bool IsOwner { get; set; }
    }

    public class InviteMemberDto
    {
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ email.")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không đúng định dạng.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên thành viên.")]
        [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự.")]
        public string FullName { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string Phone { get; set; }

        public string CompanyRole { get; set; } = "HR_STAFF"; // 'ADMIN', 'HR_MANAGER', 'HR_STAFF'
        public List<string> Permissions { get; set; } = new List<string>();
    }

    public class UpdateMemberRoleDto
    {
        [Required]
        public int MemberUserId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn vai trò mới.")]
        public string NewRole { get; set; }
    }

    public class CompanyMemberResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
}
