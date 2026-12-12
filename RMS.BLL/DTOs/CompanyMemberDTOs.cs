using System;
using System.ComponentModel.DataAnnotations;

namespace RMS.BLL.DTOs
{
    public class CompanyMemberDto
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string CompanyRole { get; set; } // 'ADMIN', 'HR_MANAGER', 'HR_STAFF'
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

        [Required(ErrorMessage = "Vui lòng chọn vai trò cho thành viên.")]
        public string CompanyRole { get; set; } = "HR_STAFF"; // 'ADMIN', 'HR_MANAGER', 'HR_STAFF'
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
