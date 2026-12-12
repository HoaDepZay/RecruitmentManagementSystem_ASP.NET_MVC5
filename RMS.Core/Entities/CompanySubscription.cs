using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("CompanySubscriptions")]
    public class CompanySubscription
    {
        public CompanySubscription()
        {
            Status = "ACTIVE";
            StartDate = DateTime.Now;
            AutoRenew = false;
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int CompanyId { get; set; }

        public int PlanId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } // PENDING, ACTIVE, EXPIRED, CANCELLED

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int RemainingBoosts { get; set; }

        public bool AutoRenew { get; set; }

        public int? ApprovedByAdminId { get; set; }

        [MaxLength(500)]
        public string Note { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        [ForeignKey("PlanId")]
        public virtual SubscriptionPlan Plan { get; set; }
    }
}
