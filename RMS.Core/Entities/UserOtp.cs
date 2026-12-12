using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("User_Otps")]
    public class UserOtp
    {
        public UserOtp()
        {
            IsUsed = false;
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(6)]
        public string OtpCode { get; set; }

        [Required]
        [MaxLength(20)]
        public string OtpType { get; set; } // 'VERIFY_EMAIL', 'FORGOT_PASSWORD'

        public DateTime ExpiredAt { get; set; }

        public bool IsUsed { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
