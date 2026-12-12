using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    /// <summary>
    /// Đánh giá của ứng viên về công ty đã từng ứng tuyển.
    /// Ràng buộc: mỗi ứng viên chỉ review 1 lần / 1 công ty.
    /// </summary>
    [Table("Company_Reviews")]
    public class CompanyReview
    {
        public CompanyReview()
        {
            IsAnonymous = false;
            Status = "VISIBLE";
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>ID ứng viên viết review</summary>
        public int CandidateId { get; set; }

        /// <summary>ID công ty được review</summary>
        public int CompanyId { get; set; }

        /// <summary>Điểm đánh giá từ 1 đến 5 sao (bắt buộc)</summary>
        [Required]
        public byte Rating { get; set; }

        /// <summary>Tiêu đề đánh giá (tùy chọn)</summary>
        [MaxLength(255)]
        public string Title { get; set; }

        /// <summary>Nội dung chi tiết đánh giá (tùy chọn)</summary>
        public string Content { get; set; }

        /// <summary>Ẩn danh: nếu true, frontend không hiển thị tên ứng viên</summary>
        public bool IsAnonymous { get; set; }

        /// <summary>Trạng thái hiển thị: 'VISIBLE' hoặc 'HIDDEN' (Admin có thể ẩn)</summary>
        [MaxLength(20)]
        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey("CandidateId")]
        public virtual Candidate Candidate { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
    }
}
