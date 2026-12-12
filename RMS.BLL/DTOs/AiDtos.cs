using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RMS.BLL.DTOs
{
    public class AiChatRequestDto
    {
        public int? ConversationId { get; set; }

        [MaxLength(4000)]
        public string Message { get; set; }
    }

    public class AiChatResponseDto
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public int ConversationId { get; set; }
        public string ConversationTitle { get; set; }
        public string Reply { get; set; }
        public List<string> ToolsCalled { get; set; } = new List<string>();
        public int TokensUsedThisTurn { get; set; }
        public AiQuotaStatusDto Quota { get; set; }
    }

    public class AiQuotaStatusDto
    {
        public int EffectiveDailyTokens { get; set; }
        public int UsedTokensToday { get; set; }
        public int RemainingTokensToday => Math.Max(0, EffectiveDailyTokens - UsedTokensToday);
        public int EffectiveDailyMessages { get; set; }
        public int UsedMessagesToday { get; set; }
        public int RemainingMessagesToday => Math.Max(0, EffectiveDailyMessages - UsedMessagesToday);
        public int BonusTokensToday { get; set; }
        public int BonusMessagesToday { get; set; }
    }

    public class AiConversationItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class AiMessageItemDto
    {
        public int Id { get; set; }
        public string Role { get; set; }
        public string Content { get; set; }
        public List<string> ToolsCalled { get; set; } = new List<string>();
        public DateTime CreatedAt { get; set; }
    }

    public class AiPermissionToggleDto
    {
        public string PermissionCode { get; set; }
        public string PermissionName { get; set; }
        public string ModuleGroup { get; set; }
        public bool IsEnabledForAi { get; set; }
    }

    public class AiSettingDto
    {
        public bool IsEnabled { get; set; } = true;
        public string AiModel { get; set; } = "gemini-3.5-flash-lite";
        public string NewApiKey { get; set; }
        public bool ClearApiKey { get; set; }
        public bool HasSavedApiKey { get; set; }
        public string MaskedApiKey { get; set; }
        public int DailyTokenLimitPerUser { get; set; } = 100000;
        public int DailyMessageLimitPerUser { get; set; } = 50;
        public int MaxHistoryMessages { get; set; } = 8;
        public int MaxOutputTokens { get; set; } = 1024;
        public int RequestsPerMinuteLimit { get; set; } = 6;
        public string AllowedModuleGroupsCsv { get; set; } = "ANALYTICS,MODERATION,CURATION_SUB,SYSTEM";
        public string AllowedPermissionsCsv { get; set; } = "";
        public string SystemSafetyPrompt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class AiStaffQuotaRowDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsSuperAdmin { get; set; }
        public int? CustomDailyTokenLimit { get; set; }
        public int? CustomDailyMessageLimit { get; set; }
        public int BonusTokensToday { get; set; }
        public int BonusMessagesToday { get; set; }
        public int UsedTokensToday { get; set; }
        public int UsedMessagesToday { get; set; }
    }

    public class AiUsageLogRowDto
    {
        public int Id { get; set; }
        public string StaffEmail { get; set; }
        public string Model { get; set; }
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
        public string ToolsCalled { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // Internal provider abstractions
    public class AiToolDeclaration
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Dictionary<string, (string Type, string Description)> Parameters { get; set; } = new();
    }

    public class AiToolCallRequest
    {
        public string Name { get; set; }
        public Dictionary<string, object> Arguments { get; set; } = new();
    }

    public class AiProviderTurnMessage
    {
        public string Role { get; set; } // "user" | "model" | "function"
        public string Text { get; set; }
        public AiToolCallRequest ToolCall { get; set; }
        public string RawModelContentPartsJson { get; set; }
        public string ToolResponseName { get; set; }
        public string ToolResponseJson { get; set; }
    }

    public class AiProviderResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public string TextReply { get; set; }
        public AiToolCallRequest ToolCall { get; set; }
        public string RawModelContentPartsJson { get; set; }
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
        public string ModelUsed { get; set; }
    }
}
