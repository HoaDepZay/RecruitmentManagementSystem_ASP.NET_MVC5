using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Users")]
    public class User
    {
        public User()
        {
            IsEmailVerified = false;
            Status = "ACTIVE";
            IsDeleted = false;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            UserOtps = new HashSet<UserOtp>();
            UserRefreshTokens = new HashSet<UserRefreshToken>();
            CompanyMembers = new HashSet<CompanyMember>();
            Notifications = new HashSet<Notification>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; }

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } // 'CANDIDATE', 'EMPLOYER', 'ADMIN'

        public bool IsEmailVerified { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } // 'ACTIVE', 'INACTIVE', 'BLOCKED'

        public bool IsInternalStaff { get; set; }

        public bool IsSuperAdmin { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public virtual ICollection<UserOtp> UserOtps { get; set; }
        public virtual ICollection<UserRefreshToken> UserRefreshTokens { get; set; }
        public virtual ICollection<CompanyMember> CompanyMembers { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }
    }
}
