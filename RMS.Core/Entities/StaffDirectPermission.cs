using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Staff_Direct_Permissions")]
    public class StaffDirectPermission
    {
        public StaffDirectPermission()
        {
            IsActive = true;
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int StaffUserId { get; set; }

        public int PermissionId { get; set; }

        public bool CanDelegate { get; set; }

        [Required]
        [MaxLength(30)]
        public string SourceType { get; set; } // 'ADMIN_GRANTED', 'REQUEST_APPROVED', 'DELEGATED'

        public int? GrantedByUserId { get; set; }

        public int? ParentDelegationId { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("StaffUserId")]
        public virtual User StaffUser { get; set; }

        [ForeignKey("PermissionId")]
        public virtual Permission Permission { get; set; }
    }
}
