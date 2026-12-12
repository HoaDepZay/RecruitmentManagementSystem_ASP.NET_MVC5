using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Report_Evidences")]
    public class ReportEvidence
    {
        public ReportEvidence()
        {
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ReportId { get; set; }

        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; }

        [MaxLength(255)]
        public string FileName { get; set; }

        [MaxLength(100)]
        public string? ContentType { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("ReportId")]
        public virtual JobReport Report { get; set; }
    }
}
