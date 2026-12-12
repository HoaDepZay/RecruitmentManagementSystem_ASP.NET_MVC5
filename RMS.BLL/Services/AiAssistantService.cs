using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Security;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public interface IAiAssistantService
    {
        AiQuotaStatusDto GetQuotaStatus(int userId);
        List<AiConversationItemDto> GetUserConversations(int userId);
        List<AiMessageItemDto> GetConversationMessages(int userId, int conversationId);
        bool ArchiveConversation(int userId, int conversationId);

        List<AiPermissionToggleDto> GetMyAiPermissionToggles(int userId);
        (bool Success, string Message) UpdateMyRevokedAiPermissions(int userId, List<string> revokedPermissions);

        Task<AiChatResponseDto> SendMessageAsync(int userId, AiChatRequestDto request, Func<string, Task> onStatus = null);

        AiSettingDto GetSettings();
        List<AiPermissionToggleDto> GetAllAiControllablePermissions();
        (bool Success, string Message) UpdateSettings(AiSettingDto dto, int adminUserId);
        List<AiStaffQuotaRowDto> GetStaffQuotas();
        (bool Success, string Message) UpdateStaffQuota(int targetUserId, int? customTokens, int? customMessages, int addBonusTokens, int addBonusMessages, int adminUserId);
        List<AiUsageLogRowDto> GetRecentUsageLogs(int take = 50);
    }

    public class AiAssistantService : IAiAssistantService
    {
        private const string EncPrefix = "ENC:";
        private const int MaxPromptLength = 4000;
        private static readonly ConcurrentDictionary<int, SemaphoreSlim> _userLocks = new ConcurrentDictionary<int, SemaphoreSlim>();
        private static readonly HashSet<string> AllowedModels = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "gemini-3.5-flash-lite",
            "gemini-2.5-flash-lite",
            "gemini-2.5-pro"
        };
        private static readonly HashSet<string> AllowedModuleGroups = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ANALYTICS",
            "MODERATION",
            "CURATION_SUB",
            "SYSTEM"
        };

        private readonly IUnitOfWork _unitOfWork;
        private readonly IAiProviderService _aiProvider;
        private readonly IAiToolExecutor _toolExecutor;
        private readonly IPermissionService _permissionService;

        public AiAssistantService(
            IUnitOfWork unitOfWork,
            IAiProviderService aiProvider,
            IAiToolExecutor toolExecutor,
            IPermissionService permissionService)
        {
            _unitOfWork = unitOfWork;
            _aiProvider = aiProvider;
            _toolExecutor = toolExecutor;
            _permissionService = permissionService;
        }

        private string ProtectApiKey(string plainKey)
        {
            if (string.IsNullOrWhiteSpace(plainKey)) return null;
            var bytes = Encoding.UTF8.GetBytes(plainKey.Trim());
            var protectedBytes = MachineKey.Protect(bytes, "RMS.AiSettings.ApiKey.v1");
            return EncPrefix + Convert.ToBase64String(protectedBytes);
        }

        private string UnprotectApiKey(string storedKey)
        {
            if (string.IsNullOrWhiteSpace(storedKey)) return null;
            if (!storedKey.StartsWith(EncPrefix, StringComparison.Ordinal))
                return storedKey.Trim();

            try
            {
                var protectedBytes = Convert.FromBase64String(storedKey.Substring(EncPrefix.Length));
                var plainBytes = MachineKey.Unprotect(protectedBytes, "RMS.AiSettings.ApiKey.v1");
                return plainBytes != null ? Encoding.UTF8.GetString(plainBytes) : null;
            }
            catch
            {
                return null;
            }
        }

        private AiSetting GetOrCreateSettings()
        {
            var s = _unitOfWork.AiSettings.GetAll().FirstOrDefault();
            if (s == null)
            {
                s = new AiSetting();
                _unitOfWork.AiSettings.Add(s);
                _unitOfWork.Complete();
            }
            return s;
        }

        public AiQuotaStatusDto GetQuotaStatus(int userId)
        {
            var setting = GetOrCreateSettings();
            var userQuota = _unitOfWork.AiUserQuotas.GetAll().FirstOrDefault(q => q.UserId == userId);
            var today = DateTime.Today;

            int bonusTokens = (userQuota != null && userQuota.BonusDate.HasValue && userQuota.BonusDate.Value.Date == today)
                ? userQuota.BonusTokens : 0;
            int bonusMsgs = (userQuota != null && userQuota.BonusDate.HasValue && userQuota.BonusDate.Value.Date == today)
                ? userQuota.BonusMessages : 0;

            int baseTokens = userQuota?.CustomDailyTokenLimit ?? setting.DailyTokenLimitPerUser;
            int baseMsgs = userQuota?.CustomDailyMessageLimit ?? setting.DailyMessageLimitPerUser;

            var todayLogs = _unitOfWork.AiUsageLogs.GetAll()
                .Where(l => l.UserId == userId && l.CreatedAt >= today)
                .ToList();

            return new AiQuotaStatusDto
            {
                EffectiveDailyTokens = baseTokens + bonusTokens,
                UsedTokensToday = todayLogs.Sum(l => l.TotalTokens),
                EffectiveDailyMessages = baseMsgs + bonusMsgs,
                UsedMessagesToday = todayLogs.Count,
                BonusTokensToday = bonusTokens,
                BonusMessagesToday = bonusMsgs
            };
        }

        public List<AiConversationItemDto> GetUserConversations(int userId)
        {
            return _unitOfWork.AiConversations.GetAll()
                .Where(c => c.UserId == userId && !c.IsArchived)
                .OrderByDescending(c => c.UpdatedAt)
                .Take(30)
                .Select(c => new AiConversationItemDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    UpdatedAt = c.UpdatedAt
                }).ToList();
        }

        public List<AiMessageItemDto> GetConversationMessages(int userId, int conversationId)
        {
            var conv = _unitOfWork.AiConversations.GetById(conversationId);
            if (conv == null || conv.UserId != userId || conv.IsArchived)
                return new List<AiMessageItemDto>();

            return _unitOfWork.AiMessages.GetAll()
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.CreatedAt)
                .Select(m => new AiMessageItemDto
                {
                    Id = m.Id,
                    Role = m.Role,
                    Content = m.Content,
                    ToolsCalled = string.IsNullOrWhiteSpace(m.ToolsCalledJson)
                        ? new List<string>()
                        : (JsonSerializer.Deserialize<List<string>>(m.ToolsCalledJson) ?? new List<string>()),
                    CreatedAt = m.CreatedAt
                }).ToList();
        }

        public bool ArchiveConversation(int userId, int conversationId)
        {
            var conv = _unitOfWork.AiConversations.GetById(conversationId);
            if (conv == null || conv.UserId != userId) return false;
            conv.IsArchived = true;
            conv.UpdatedAt = DateTime.Now;
            _unitOfWork.AiConversations.Update(conv);
            _unitOfWork.Complete();
            return true;
        }

        public List<AiPermissionToggleDto> GetMyAiPermissionToggles(int userId)
        {
            var userQuota = _unitOfWork.AiUserQuotas.GetAll().FirstOrDefault(q => q.UserId == userId);
            var revoked = (userQuota?.RevokedAiPermissionsCsv ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToUpperInvariant())
                .ToHashSet();

            var list = new List<AiPermissionToggleDto>();
            foreach (var p in _toolExecutor.GetControllablePermissions())
            {
                if (_permissionService.HasPermission(userId, p.PermissionCode))
                {
                    list.Add(new AiPermissionToggleDto
                    {
                        PermissionCode = p.PermissionCode,
                        PermissionName = p.Label,
                        ModuleGroup = p.ModuleGroup,
                        IsEnabledForAi = !revoked.Contains(p.PermissionCode.ToUpperInvariant())
                    });
                }
            }
            return list;
        }

        public (bool Success, string Message) UpdateMyRevokedAiPermissions(int userId, List<string> revokedPermissions)
        {
            var userQuota = _unitOfWork.AiUserQuotas.GetAll().FirstOrDefault(q => q.UserId == userId);
            if (userQuota == null)
            {
                userQuota = new AiUserQuota { UserId = userId };
                _unitOfWork.AiUserQuotas.Add(userQuota);
            }

            var validCodes = _toolExecutor.GetControllablePermissions()
                .Select(p => p.PermissionCode.ToUpperInvariant())
                .ToHashSet();

            var clean = (revokedPermissions ?? new List<string>())
                .Select(x => x.Trim().ToUpperInvariant())
                .Where(x => !string.IsNullOrEmpty(x) && validCodes.Contains(x))
                .Distinct()
                .ToList();

            userQuota.RevokedAiPermissionsCsv = string.Join(",", clean);
            userQuota.UpdatedByUserId = userId;
            userQuota.UpdatedAt = DateTime.Now;
            _unitOfWork.Complete();
            return (true, "Đã cập nhật quyền truy cập của Trợ lý AI theo thiết lập riêng của bạn.");
        }

        private string LoadRoutingGuide()
        {
            var paths = new[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "ai_routing_guide.md"),
                Path.Combine(Directory.GetCurrentDirectory(), "RMS.Web", "App_Data", "ai_routing_guide.md")
            };
            foreach (var p in paths)
            {
                if (File.Exists(p))
                {
                    return File.ReadAllText(p);
                }
            }
            return "";
        }

        public async Task<AiChatResponseDto> SendMessageAsync(int userId, AiChatRequestDto request, Func<string, Task> onStatus = null)
        {
            // 0. Real-time check user active status & internal staff role
            var activeUser = _unitOfWork.Users.GetAll()
                .FirstOrDefault(u => u.Id == userId && !u.IsDeleted && u.Status == "ACTIVE" && (u.IsSuperAdmin || u.IsInternalStaff));
            if (activeUser == null)
            {
                return new AiChatResponseDto
                {
                    Success = false,
                    ErrorMessage = "Tài khoản của bạn đã bị khóa hoặc không còn quyền truy cập Trợ lý AI."
                };
            }

            var setting = GetOrCreateSettings();
            if (!setting.IsEnabled)
            {
                return new AiChatResponseDto
                {
                    Success = false,
                    ErrorMessage = "Trợ lý AI hiện đang tạm tắt bởi Quản trị viên.",
                    Quota = GetQuotaStatus(userId)
                };
            }

            var text = (request?.Message ?? "").Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                return new AiChatResponseDto
                {
                    Success = false,
                    ErrorMessage = "Vui lòng nhập nội dung câu hỏi.",
                    Quota = GetQuotaStatus(userId)
                };
            }

            if (text.Length > MaxPromptLength)
            {
                return new AiChatResponseDto
                {
                    Success = false,
                    ErrorMessage = $"Câu hỏi quá dài (tối đa {MaxPromptLength:N0} ký tự). Vui lòng rút gọn nội dung.",
                    Quota = GetQuotaStatus(userId)
                };
            }

            var userLock = _userLocks.GetOrAdd(userId, _ => new SemaphoreSlim(1, 1));
            await userLock.WaitAsync();
            try
            {
                return await ExecuteSendMessageLockedAsync(userId, request, text, setting, onStatus);
            }
            finally
            {
                userLock.Release();
            }
        }

        private async Task<AiChatResponseDto> ExecuteSendMessageLockedAsync(int userId, AiChatRequestDto request, string text, AiSetting setting, Func<string, Task> onStatus)
        {

            // 1. Check Daily Quota
            var quota = GetQuotaStatus(userId);
            if (quota.RemainingMessagesToday <= 0 || quota.RemainingTokensToday <= 0)
            {
                return new AiChatResponseDto
                {
                    Success = false,
                    ErrorMessage = $"Bạn đã hết hạn mức sử dụng AI hôm nay ({quota.UsedMessagesToday}/{quota.EffectiveDailyMessages} lượt, {quota.UsedTokensToday:N0}/{quota.EffectiveDailyTokens:N0} tokens). Hạn mức sẽ đặt lại vào 00:00 ngày mai hoặc liên hệ Admin để cấp thêm.",
                    Quota = quota
                };
            }

            // 2. Check RPM Rate Limit
            var oneMinuteAgo = DateTime.Now.AddMinutes(-1);
            int recentCount = _unitOfWork.AiUsageLogs.GetAll().Count(l => l.UserId == userId && l.CreatedAt >= oneMinuteAgo);
            if (recentCount >= setting.RequestsPerMinuteLimit)
            {
                return new AiChatResponseDto
                {
                    Success = false,
                    ErrorMessage = $"Bạn đang gửi quá nhanh (tối đa {setting.RequestsPerMinuteLimit} lượt/phút). Vui lòng đợi vài giây rồi thử lại.",
                    Quota = quota
                };
            }

            // 3. Get or Create Conversation (isolated by userId)
            AiConversation conv = null;
            if (request.ConversationId.HasValue && request.ConversationId.Value > 0)
            {
                conv = _unitOfWork.AiConversations.GetById(request.ConversationId.Value);
                if (conv != null && (conv.UserId != userId || conv.IsArchived))
                {
                    conv = null;
                }
            }

            if (conv == null)
            {
                var title = text.Length > 60 ? text.Substring(0, 60) + "..." : text;
                conv = new AiConversation
                {
                    UserId = userId,
                    Title = title,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _unitOfWork.AiConversations.Add(conv);
                _unitOfWork.Complete();
            }

            // Save User Message
            var userMsg = new AiMessage
            {
                ConversationId = conv.Id,
                Role = "USER",
                Content = text,
                CreatedAt = DateTime.Now
            };
            _unitOfWork.AiMessages.Add(userMsg);
            _unitOfWork.Complete();

            // 4. Build Sliding Window History
            int maxHist = Math.Max(2, Math.Min(20, setting.MaxHistoryMessages));
            var historyMsgs = _unitOfWork.AiMessages.GetAll()
                .Where(m => m.ConversationId == conv.Id)
                .OrderByDescending(m => m.CreatedAt)
                .Take(maxHist)
                .OrderBy(m => m.CreatedAt)
                .ToList();

            var providerConversation = historyMsgs.Select(m => new AiProviderTurnMessage
            {
                Role = m.Role == "USER" ? "user" : "model",
                Text = m.Content
            }).ToList();

            var routingGuide = LoadRoutingGuide();
            var systemInstruction = $"{setting.SystemSafetyPrompt}\n\n{routingGuide}";
            var tools = _toolExecutor.GetToolDeclarations();

            var calledTools = new List<string>();
            int sumPromptTokens = 0, sumCompTokens = 0, sumTotalTokens = 0;
            string finalReply = "";
            string modelUsed = "gemini-3.5-flash-lite";

            if (onStatus != null) await onStatus("AI đang phân tích câu hỏi...");

            var plainApiKey = UnprotectApiKey(setting.ApiKey);

            // 5. Function Calling loop (max 3 tool rounds)
            for (int round = 0; round < 4; round++)
            {
                var turnResult = await _aiProvider.GenerateTurnAsync(systemInstruction, providerConversation, tools, setting.MaxOutputTokens, plainApiKey, setting.AiModel);
                modelUsed = turnResult.ModelUsed ?? modelUsed;
                sumPromptTokens += turnResult.PromptTokens;
                sumCompTokens += turnResult.CompletionTokens;
                sumTotalTokens += turnResult.TotalTokens;

                if (!turnResult.Success)
                {
                    finalReply = turnResult.ErrorMessage;
                    var errMsg = new AiMessage
                    {
                        ConversationId = conv.Id,
                        Role = "ASSISTANT",
                        Content = finalReply,
                        CreatedAt = DateTime.Now
                    };
                    _unitOfWork.AiMessages.Add(errMsg);
                    conv.UpdatedAt = DateTime.Now;
                    _unitOfWork.AiConversations.Update(conv);
                    _unitOfWork.Complete();

                    return new AiChatResponseDto
                    {
                        Success = false,
                        ErrorMessage = finalReply,
                        ConversationId = conv.Id,
                        ConversationTitle = conv.Title,
                        Reply = finalReply,
                        Quota = GetQuotaStatus(userId)
                    };
                }

                if (turnResult.ToolCall != null)
                {
                    calledTools.Add(turnResult.ToolCall.Name);
                    if (onStatus != null) await onStatus($"Đang kiểm tra quyền & tra cứu dữ liệu ({turnResult.ToolCall.Name})...");

                    var (tName, tJson) = await _toolExecutor.ExecuteToolAsync(userId, turnResult.ToolCall);

                    providerConversation.Add(new AiProviderTurnMessage
                    {
                        Role = "model",
                        ToolCall = turnResult.ToolCall,
                        RawModelContentPartsJson = turnResult.RawModelContentPartsJson
                    });
                    providerConversation.Add(new AiProviderTurnMessage
                    {
                        Role = "function",
                        ToolResponseName = tName,
                        ToolResponseJson = tJson
                    });
                    continue;
                }

                finalReply = string.IsNullOrWhiteSpace(turnResult.TextReply)
                    ? "Tôi chưa tìm thấy thông tin phù hợp để trả lời câu hỏi này."
                    : turnResult.TextReply;
                break;
            }

            // 6. Save Assistant Message & Usage Log
            var assistantMsg = new AiMessage
            {
                ConversationId = conv.Id,
                Role = "ASSISTANT",
                Content = finalReply,
                ToolsCalledJson = calledTools.Any() ? JsonSerializer.Serialize(calledTools) : null,
                CreatedAt = DateTime.Now
            };
            _unitOfWork.AiMessages.Add(assistantMsg);

            conv.UpdatedAt = DateTime.Now;
            _unitOfWork.AiConversations.Update(conv);

            _unitOfWork.AiUsageLogs.Add(new AiUsageLog
            {
                UserId = userId,
                Provider = "Gemini",
                Model = modelUsed,
                PromptTokens = sumPromptTokens,
                CompletionTokens = sumCompTokens,
                TotalTokens = sumTotalTokens,
                ToolsCalled = calledTools.Any() ? string.Join(", ", calledTools) : "DIRECT_REPLY",
                CreatedAt = DateTime.Now
            });

            _unitOfWork.Complete();

            return new AiChatResponseDto
            {
                Success = true,
                ConversationId = conv.Id,
                ConversationTitle = conv.Title,
                Reply = finalReply,
                ToolsCalled = calledTools,
                TokensUsedThisTurn = sumTotalTokens,
                Quota = GetQuotaStatus(userId)
            };
        }

        public AiSettingDto GetSettings()
        {
            var s = GetOrCreateSettings();
            var plainKey = UnprotectApiKey(s.ApiKey);
            var hasKey = !string.IsNullOrWhiteSpace(plainKey);
            string masked = "";
            if (hasKey)
            {
                var k = plainKey.Trim();
                masked = k.Length > 8 ? $"{k.Substring(0, 4)}••••••••{k.Substring(k.Length - 4)}" : "••••••••";
            }

            return new AiSettingDto
            {
                IsEnabled = s.IsEnabled,
                AiModel = string.IsNullOrWhiteSpace(s.AiModel) ? "gemini-3.5-flash-lite" : s.AiModel,
                HasSavedApiKey = hasKey,
                MaskedApiKey = masked,
                DailyTokenLimitPerUser = s.DailyTokenLimitPerUser,
                DailyMessageLimitPerUser = s.DailyMessageLimitPerUser,
                MaxHistoryMessages = s.MaxHistoryMessages,
                MaxOutputTokens = s.MaxOutputTokens,
                RequestsPerMinuteLimit = s.RequestsPerMinuteLimit,
                AllowedModuleGroupsCsv = s.AllowedModuleGroupsCsv ?? "",
                AllowedPermissionsCsv = s.AllowedPermissionsCsv ?? "",
                SystemSafetyPrompt = s.SystemSafetyPrompt ?? "",
                UpdatedAt = s.UpdatedAt
            };
        }

        public List<AiPermissionToggleDto> GetAllAiControllablePermissions()
        {
            return _toolExecutor.GetControllablePermissions()
                .Select(p => new AiPermissionToggleDto
                {
                    PermissionCode = p.PermissionCode,
                    PermissionName = p.Label,
                    ModuleGroup = p.ModuleGroup,
                    IsEnabledForAi = false
                })
                .ToList();
        }

        public (bool Success, string Message) UpdateSettings(AiSettingDto dto, int adminUserId)
        {
            var s = GetOrCreateSettings();
            s.IsEnabled = dto.IsEnabled;
            if (!string.IsNullOrWhiteSpace(dto.AiModel) && AllowedModels.Contains(dto.AiModel.Trim()))
                s.AiModel = dto.AiModel.Trim();

            string keyAction = "unchanged";
            if (dto.ClearApiKey)
            {
                s.ApiKey = null;
                keyAction = "cleared";
            }
            else if (!string.IsNullOrWhiteSpace(dto.NewApiKey))
            {
                s.ApiKey = ProtectApiKey(dto.NewApiKey);
                keyAction = "updated_encrypted";
            }

            var validPerms = _toolExecutor.GetControllablePermissions()
                .Select(p => p.PermissionCode.ToUpperInvariant())
                .ToHashSet();

            var cleanGroups = (dto.AllowedModuleGroupsCsv ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToUpperInvariant())
                .Where(x => AllowedModuleGroups.Contains(x))
                .Distinct();

            var cleanPerms = (dto.AllowedPermissionsCsv ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToUpperInvariant())
                .Where(x => validPerms.Contains(x))
                .Distinct();

            s.DailyTokenLimitPerUser = Math.Max(1000, Math.Min(10000000, dto.DailyTokenLimitPerUser));
            s.DailyMessageLimitPerUser = Math.Max(1, Math.Min(5000, dto.DailyMessageLimitPerUser));
            s.MaxHistoryMessages = Math.Max(2, Math.Min(20, dto.MaxHistoryMessages));
            s.MaxOutputTokens = Math.Max(256, Math.Min(4096, dto.MaxOutputTokens));
            s.RequestsPerMinuteLimit = Math.Max(1, Math.Min(60, dto.RequestsPerMinuteLimit));
            s.AllowedModuleGroupsCsv = string.Join(",", cleanGroups);
            s.AllowedPermissionsCsv = string.Join(",", cleanPerms);
            s.SystemSafetyPrompt = (dto.SystemSafetyPrompt ?? "").Trim();
            s.UpdatedByUserId = adminUserId;
            s.UpdatedAt = DateTime.Now;
            _unitOfWork.AiSettings.Update(s);

            _unitOfWork.StaffAuditLogs.Add(new StaffAuditLog
            {
                ActorUserId = adminUserId,
                ActionType = "AI_SETTINGS_UPDATED",
                Detail = $"IsEnabled={s.IsEnabled}; Model={s.AiModel}; ApiKey={keyAction}; Groups={s.AllowedModuleGroupsCsv}; Perms={s.AllowedPermissionsCsv}; DailyTokens={s.DailyTokenLimitPerUser}; RPM={s.RequestsPerMinuteLimit}"
            });

            _unitOfWork.Complete();
            return (true, "Đã cập nhật cấu hình Trợ lý AI toàn hệ thống (API Key được mã hóa an toàn).");
        }

        public List<AiStaffQuotaRowDto> GetStaffQuotas()
        {
            var today = DateTime.Today;
            var staffUsers = _unitOfWork.Users.GetAll()
                .Where(u => !u.IsDeleted && u.Status == "ACTIVE" && (u.IsSuperAdmin || u.IsInternalStaff))
                .OrderByDescending(u => u.IsSuperAdmin)
                .ThenBy(u => u.Email)
                .ToList();

            var profiles = _unitOfWork.InternalStaffProfiles.GetAll().ToDictionary(p => p.UserId, p => p.FullName);
            var quotas = _unitOfWork.AiUserQuotas.GetAll().ToDictionary(q => q.UserId, q => q);
            var todayLogs = _unitOfWork.AiUsageLogs.GetAll()
                .Where(l => l.CreatedAt >= today)
                .GroupBy(l => l.UserId)
                .ToDictionary(g => g.Key, g => g.ToList());

            return staffUsers.Select(u =>
            {
                quotas.TryGetValue(u.Id, out var q);
                todayLogs.TryGetValue(u.Id, out var logs);
                bool hasBonusToday = q != null && q.BonusDate.HasValue && q.BonusDate.Value.Date == today;

                return new AiStaffQuotaRowDto
                {
                    UserId = u.Id,
                    FullName = profiles.TryGetValue(u.Id, out var fn) ? fn : (u.IsSuperAdmin ? "Super Admin" : u.Email),
                    Email = u.Email,
                    IsSuperAdmin = u.IsSuperAdmin,
                    CustomDailyTokenLimit = q?.CustomDailyTokenLimit,
                    CustomDailyMessageLimit = q?.CustomDailyMessageLimit,
                    BonusTokensToday = hasBonusToday ? q!.BonusTokens : 0,
                    BonusMessagesToday = hasBonusToday ? q!.BonusMessages : 0,
                    UsedTokensToday = logs?.Sum(x => x.TotalTokens) ?? 0,
                    UsedMessagesToday = logs?.Count ?? 0
                };
            }).ToList();
        }

        public (bool Success, string Message) UpdateStaffQuota(int targetUserId, int? customTokens, int? customMessages, int addBonusTokens, int addBonusMessages, int adminUserId)
        {
            var q = _unitOfWork.AiUserQuotas.GetAll().FirstOrDefault(x => x.UserId == targetUserId);
            if (q == null)
            {
                q = new AiUserQuota { UserId = targetUserId };
                _unitOfWork.AiUserQuotas.Add(q);
            }

            q.CustomDailyTokenLimit = customTokens.HasValue && customTokens.Value > 0 ? customTokens.Value : (int?)null;
            q.CustomDailyMessageLimit = customMessages.HasValue && customMessages.Value > 0 ? customMessages.Value : (int?)null;

            var today = DateTime.Today;
            if (!q.BonusDate.HasValue || q.BonusDate.Value.Date != today)
            {
                q.BonusTokens = 0;
                q.BonusMessages = 0;
                q.BonusDate = today;
            }
            if (addBonusTokens > 0) q.BonusTokens += addBonusTokens;
            if (addBonusMessages > 0) q.BonusMessages += addBonusMessages;

            q.UpdatedByUserId = adminUserId;
            q.UpdatedAt = DateTime.Now;

            _unitOfWork.StaffAuditLogs.Add(new StaffAuditLog
            {
                ActorUserId = adminUserId,
                TargetUserId = targetUserId,
                ActionType = "AI_QUOTA_UPDATED",
                Detail = $"CustomTokens={q.CustomDailyTokenLimit}; CustomMsgs={q.CustomDailyMessageLimit}; +BonusTokens={addBonusTokens}; +BonusMsgs={addBonusMessages}"
            });

            _unitOfWork.Complete();
            return (true, "Đã cập nhật hạn mức & cấp bổ sung AI quota cho nhân viên.");
        }

        public List<AiUsageLogRowDto> GetRecentUsageLogs(int take = 50)
        {
            var users = _unitOfWork.Users.GetAll().ToDictionary(u => u.Id, u => u.Email);
            return _unitOfWork.AiUsageLogs.GetAll()
                .OrderByDescending(l => l.CreatedAt)
                .Take(take)
                .Select(l => new AiUsageLogRowDto
                {
                    Id = l.Id,
                    StaffEmail = users.TryGetValue(l.UserId, out var em) ? em : $"User #{l.UserId}",
                    Model = l.Model ?? "",
                    PromptTokens = l.PromptTokens,
                    CompletionTokens = l.CompletionTokens,
                    TotalTokens = l.TotalTokens,
                    ToolsCalled = l.ToolsCalled ?? "",
                    CreatedAt = l.CreatedAt
                }).ToList();
        }
    }
}
