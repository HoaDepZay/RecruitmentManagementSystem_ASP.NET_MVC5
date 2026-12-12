using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Ai_Usage_Logs")]
    public class AiUsageLog
    {
        public AiUsageLog()
        {
            Provider = "Gemini";
            Model = "gemini-3.5-flash-lite";
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserId { get; set; }

        [MaxLength(50)]
        public string Provider { get; set; }

        [MaxLength(100)]
        public string Model { get; set; }

        public int PromptTokens { get; set; }

        public int CompletionTokens { get; set; }

        public int TotalTokens { get; set; }

        [MaxLength(500)]
        public string ToolsCalled { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
