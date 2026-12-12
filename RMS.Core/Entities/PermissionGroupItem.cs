using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Permission_Group_Items")]
    public class PermissionGroupItem
    {
        public int GroupId { get; set; }

        public int PermissionId { get; set; }

        public bool CanDelegate { get; set; }

        [ForeignKey("GroupId")]
        public virtual PermissionGroup PermissionGroup { get; set; }

        [ForeignKey("PermissionId")]
        public virtual Permission Permission { get; set; }
    }
}
