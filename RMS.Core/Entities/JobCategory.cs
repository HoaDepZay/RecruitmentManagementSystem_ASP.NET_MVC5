using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Job_Categories")]
    public class JobCategory
    {
        [Key, Column(Order = 0)]
        public int JobId { get; set; }

        [Key, Column(Order = 1)]
        public int CategoryId { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }
    }
}
