using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Job_SubCategories")]
    public class JobSubCategory
    {
        [Key, Column(Order = 0)]
        public int JobId { get; set; }

        [Key, Column(Order = 1)]
        public int SubCategoryId { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }

        [ForeignKey("SubCategoryId")]
        public virtual SubCategory SubCategory { get; set; }
    }
}
