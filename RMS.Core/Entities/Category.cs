using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Categories")]
    public class Category
    {
        public Category()
        {
            JobCategories = new HashSet<JobCategory>();
            SubCategories = new HashSet<SubCategory>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public virtual ICollection<JobCategory> JobCategories { get; set; }
        public virtual ICollection<SubCategory> SubCategories { get; set; }
    }
}
