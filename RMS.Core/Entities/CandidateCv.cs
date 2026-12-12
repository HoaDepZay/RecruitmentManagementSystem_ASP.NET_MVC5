using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Candidate_Cvs")]
    public class CandidateCv
    {
        public CandidateCv()
        {
            IsDefault = false;
            IsDeleted = false;
            CreatedAt = DateTime.Now;
            Applications = new HashSet<Application>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int CandidateId { get; set; }

        [Required]
        [MaxLength(255)]
        public string CvName { get; set; }

        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; }

        public bool IsDefault { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("CandidateId")]
        public virtual Candidate Candidate { get; set; }

        public virtual ICollection<Application> Applications { get; set; }
    }
}
