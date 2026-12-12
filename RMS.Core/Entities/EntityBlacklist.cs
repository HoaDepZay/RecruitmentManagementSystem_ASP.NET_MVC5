using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Entity_Blacklists")]
    public class EntityBlacklist
    {
        public EntityBlacklist()
        {
            IsActive = true;
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string EntityType { get; set; } // 'TAX_CODE', 'EMAIL_DOMAIN', 'PHONE_ZALO'

        [Required]
        [MaxLength(255)]
        public string EntityValue { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }

        public int? SourceCompanyId { get; set; }

        public int? CreatedByUserId { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }
    }
}
