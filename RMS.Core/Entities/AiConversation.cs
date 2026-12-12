using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Ai_Conversations")]
    public class AiConversation
    {
        public AiConversation()
        {
            Title = "Cuộc trò chuyện mới";
            IsArchived = false;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            Messages = new HashSet<AiMessage>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        public bool IsArchived { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public virtual ICollection<AiMessage> Messages { get; set; }
    }
}
