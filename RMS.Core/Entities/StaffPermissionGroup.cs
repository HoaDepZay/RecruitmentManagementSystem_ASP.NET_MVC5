using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Staff_Permission_Groups")]
    public class StaffPermissionGroup
    {
        public StaffPermissionGroup()
        {
            AssignedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int StaffUserId { get; set; }

        public int GroupId { get; set; }

        public int? AssignedByUserId { get; set; }

        public DateTime AssignedAt { get; set; }

        [ForeignKey("StaffUserId")]
        public virtual User StaffUser { get; set; }

        [ForeignKey("GroupId")]
        public virtual PermissionGroup PermissionGroup { get; set; }
    }
}
