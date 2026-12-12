using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("SubscriptionPlans")]
    public class SubscriptionPlan
    {
        public SubscriptionPlan()
        {
            DurationDays = 30;
            MaxActiveJobs = 5;
            BoostCreditsPerCycle = 0;
            BoostDurationDays = 7;
            FeaturedCompanySlot = false;
            IsActive = true;
            DisplayOrder = 1;
            CompanySubscriptions = new HashSet<CompanySubscription>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Code { get; set; } // FREE, GROWTH, PRO, ENTERPRISE

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public decimal PriceMonthly { get; set; }

        public int DurationDays { get; set; }

        public int MaxActiveJobs { get; set; }

        public int BoostCreditsPerCycle { get; set; }

        public int BoostDurationDays { get; set; }

        public bool FeaturedCompanySlot { get; set; }

        [MaxLength(30)]
        public string BadgeLabel { get; set; }

        public bool IsActive { get; set; }

        public int DisplayOrder { get; set; }

        public virtual ICollection<CompanySubscription> CompanySubscriptions { get; set; }
    }
}
