using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Permissions")]
    public class Permission
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Code { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [Required]
        [MaxLength(50)]
        public string ModuleGroup { get; set; } // ANALYTICS, MODERATION, CURATION_SUB, SYSTEM, STAFF_HR

        [MaxLength(300)]
        public string Description { get; set; }

        public bool IsSensitive { get; set; }
    }
}
