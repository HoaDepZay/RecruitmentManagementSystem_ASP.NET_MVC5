using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Ai_Messages")]
    public class AiMessage
    {
        public AiMessage()
        {
            Role = "USER";
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ConversationId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } // 'USER', 'ASSISTANT'

        [Required]
        public string Content { get; set; }

        [MaxLength(1000)]
        public string ToolsCalledJson { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("ConversationId")]
        public virtual AiConversation Conversation { get; set; }
    }
}
