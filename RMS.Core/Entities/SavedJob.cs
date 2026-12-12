using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Saved_Jobs")]
    public class SavedJob
    {
        public SavedJob()
        {
            CreatedAt = DateTime.Now;
        }

        [Key, Column(Order = 0)]
        public int CandidateId { get; set; }

        [Key, Column(Order = 1)]
        public int JobId { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("CandidateId")]
        public virtual Candidate Candidate { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }
    }
}
