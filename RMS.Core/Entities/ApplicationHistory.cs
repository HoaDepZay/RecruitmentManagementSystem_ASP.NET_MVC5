using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Application_Histories")]
    public class ApplicationHistory
    {
        public ApplicationHistory()
        {
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        [MaxLength(20)]
        public string OldStatus { get; set; }

        [Required]
        [MaxLength(20)]
        public string NewStatus { get; set; }

        [MaxLength(500)]
        public string Note { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("ApplicationId")]
        public virtual Application Application { get; set; }
    }
}
