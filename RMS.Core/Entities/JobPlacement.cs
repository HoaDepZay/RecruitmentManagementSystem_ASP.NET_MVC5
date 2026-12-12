using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("JobPlacements")]
    public class JobPlacement
    {
        public JobPlacement()
        {
            Priority = 100;
            Source = "ADMIN_MANUAL";
            StartAt = DateTime.Now;
            IsActive = true;
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int JobId { get; set; }

        public int SectionId { get; set; }

        public int Priority { get; set; }

        [MaxLength(30)]
        public string BadgeText { get; set; }

        [MaxLength(20)]
        public string BadgeColor { get; set; } // rose, amber, emerald, indigo

        [Required]
        [MaxLength(30)]
        public string Source { get; set; } // ADMIN_MANUAL, SUBSCRIPTION_BOOST

        public DateTime StartAt { get; set; }

        public DateTime? EndAt { get; set; }

        public bool IsActive { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }

        [ForeignKey("SectionId")]
        public virtual PlacementSection Section { get; set; }
    }
}
