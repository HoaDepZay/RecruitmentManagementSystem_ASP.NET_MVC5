using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("PlacementSections")]
    public class PlacementSection
    {
        public PlacementSection()
        {
            MaxSlots = 12;
            IsActive = true;
            JobPlacements = new HashSet<JobPlacement>();
            CompanyPlacements = new HashSet<CompanyPlacement>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } // HOME_BEST_JOBS, HOME_ATTRACTIVE_JOBS, SEARCH_JOB_TOP, HOME_TOP_BRANDS, COMPANY_FEATURED

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [Required]
        [MaxLength(20)]
        public string TargetType { get; set; } // JOB, COMPANY

        public int MaxSlots { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<JobPlacement> JobPlacements { get; set; }
        public virtual ICollection<CompanyPlacement> CompanyPlacements { get; set; }
    }
}
