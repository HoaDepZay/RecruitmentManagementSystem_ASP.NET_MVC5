using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Staff_Audit_Logs")]
    public class StaffAuditLog
    {
        public StaffAuditLog()
        {
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ActorUserId { get; set; }

        public int? TargetUserId { get; set; }

        [Required]
        [MaxLength(60)]
        public string ActionType { get; set; }

        [MaxLength(1000)]
        public string Detail { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
