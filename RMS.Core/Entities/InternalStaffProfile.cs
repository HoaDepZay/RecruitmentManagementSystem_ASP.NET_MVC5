using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Internal_Staff_Profiles")]
    public class InternalStaffProfile
    {
        public InternalStaffProfile()
        {
            Status = "ACTIVE";
            JoinedAt = DateTime.Now;
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(150)]
        public string FullName { get; set; }

        [MaxLength(30)]
        public string Phone { get; set; }

        [MaxLength(250)]
        public string DepartmentNote { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } // 'ACTIVE', 'SUSPENDED'

        public int? InvitedByUserId { get; set; }

        public DateTime JoinedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
