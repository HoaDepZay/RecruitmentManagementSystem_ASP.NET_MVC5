using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Internal_Staff_Invitations")]
    public class InternalStaffInvitation
    {
        public InternalStaffInvitation()
        {
            Status = "PENDING";
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; }

        [Required]
        [MaxLength(150)]
        public string FullName { get; set; }

        [MaxLength(250)]
        public string DepartmentNote { get; set; }

        [Required]
        [MaxLength(120)]
        public string Token { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } // 'PENDING', 'ACCEPTED', 'EXPIRED', 'REVOKED'

        public string InitialGroupIdsJson { get; set; }

        public string InitialPermissionsJson { get; set; }

        public int InvitedByUserId { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
