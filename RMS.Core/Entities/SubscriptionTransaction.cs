using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("SubscriptionTransactions")]
    public class SubscriptionTransaction
    {
        public SubscriptionTransaction()
        {
            PaymentMethod = "BANK_TRANSFER";
            Status = "PENDING";
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int CompanyId { get; set; }

        public int PlanId { get; set; }

        public int? SubscriptionId { get; set; }

        public decimal Amount { get; set; }

        [Required]
        [MaxLength(30)]
        public string PaymentMethod { get; set; } // ADMIN_GRANT, BANK_TRANSFER, VNPAY, MOMO

        [MaxLength(100)]
        public string TransactionCode { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } // PENDING, PAID, FAILED, REFUNDED

        [MaxLength(500)]
        public string ProofImageUrl { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? PaidAt { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        [ForeignKey("PlanId")]
        public virtual SubscriptionPlan Plan { get; set; }
    }
}
