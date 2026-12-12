using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Ai_User_Quotas")]
    public class AiUserQuota
    {
        public AiUserQuota()
        {
            BonusTokens = 0;
            BonusMessages = 0;
            UpdatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int? CustomDailyTokenLimit { get; set; }

        public int? CustomDailyMessageLimit { get; set; }

        public int BonusTokens { get; set; }

        public int BonusMessages { get; set; }

        public DateTime? BonusDate { get; set; }

        [MaxLength(1000)]
        public string RevokedAiPermissionsCsv { get; set; }

        public int? UpdatedByUserId { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
