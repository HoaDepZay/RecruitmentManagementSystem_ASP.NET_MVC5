using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Job_Locations")]
    public class JobLocation
    {
        [Key, Column(Order = 0)]
        public int JobId { get; set; }

        [Key, Column(Order = 1)]
        public int LocationId { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }

        [ForeignKey("LocationId")]
        public virtual Location Location { get; set; }
    }
}
