using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Permission_Requests")]
    public class PermissionRequest
    {
        public PermissionRequest()
        {
            Status = "PENDING";
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int RequesterUserId { get; set; }

        public int PermissionId { get; set; }

        [Required]
        [MaxLength(500)]
        public string RequestReason { get; set; }

        public bool RequestCanDelegate { get; set; }

        public int? RequestedDays { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } // 'PENDING', 'APPROVED', 'REJECTED'

        public int? ReviewedByUserId { get; set; }

        [MaxLength(50)]
        public string BatchCode { get; set; }

        [MaxLength(500)]
        public string ReviewNote { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("RequesterUserId")]
        public virtual User RequesterUser { get; set; }

        [ForeignKey("PermissionId")]
        public virtual Permission Permission { get; set; }
    }
}
