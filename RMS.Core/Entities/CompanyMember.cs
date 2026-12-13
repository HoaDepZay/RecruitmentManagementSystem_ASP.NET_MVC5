using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Company_Members")]
    public class CompanyMember
    {
        public CompanyMember()
        {
            CompanyRole = "HR_STAFF";
            JoinedAt = DateTime.Now;
        }

        [Key, Column(Order = 0)]
        public int CompanyId { get; set; }

        [Key, Column(Order = 1)]
        public int UserId { get; set; }

        [MaxLength(50)]
        public string CompanyRole { get; set; } // 'ADMIN', 'HR_MANAGER', 'HR_STAFF'

        public string? PermissionsJson { get; set; }

        public DateTime JoinedAt { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
