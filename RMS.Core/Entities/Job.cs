using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Jobs")]
    public class Job
    {
        public Job()
        {
            Quantity = 1;
            IsSalaryAgreement = false;
            Status = "PUBLISHED";
            IsDeleted = false;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            JobCategories = new HashSet<JobCategory>();
            JobSubCategories = new HashSet<JobSubCategory>();
            JobLocations = new HashSet<JobLocation>();
            SavedJobs = new HashSet<SavedJob>();
            Applications = new HashSet<Application>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int CompanyId { get; set; }

        public int? LevelId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        public decimal? SalaryMin { get; set; }

        public decimal? SalaryMax { get; set; }

        public bool IsSalaryAgreement { get; set; }

        [Required]
        public string JobDescription { get; set; }

        public string Requirements { get; set; }

        [Required]
        public string Benefits { get; set; }

        public int Quantity { get; set; }

        [MaxLength(50)]
        public string JobType { get; set; } // 'FULL_TIME', 'PART_TIME', 'REMOTE'

        [MaxLength(100)]
        public string EducationLevel { get; set; }

        [MaxLength(100)]
        public string ExperienceRequired { get; set; }

        [MaxLength(150)]
        public string WorkProvince { get; set; }

        [MaxLength(150)]
        public string WorkWard { get; set; }

        public DateTime Deadline { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } // 'PUBLISHED', 'CLOSED', 'EXPIRED'

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        [ForeignKey("LevelId")]
        public virtual Level Level { get; set; }

        public virtual ICollection<JobCategory> JobCategories { get; set; }
        public virtual ICollection<JobSubCategory> JobSubCategories { get; set; }
        public virtual ICollection<JobLocation> JobLocations { get; set; }
        public virtual ICollection<SavedJob> SavedJobs { get; set; }
        public virtual ICollection<Application> Applications { get; set; }
    }
}
