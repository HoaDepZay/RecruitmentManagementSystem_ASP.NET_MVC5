using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public interface ITrustSafetyService
    {
        IReadOnlyList<ReportReasonInfo> GetReasonCatalog();
        string GetReasonLabel(string reasonCode);
        bool IsScamReason(string reasonCode);

        Task<ReportEligibilityDto> CheckReportEligibilityAsync(int? userId, string targetType, int targetId);
        Task<(bool Success, string Message, bool AutoQuarantined)> SubmitReportAsync(int userId, SubmitReportRequestDto request);

        List<GroupedReportTargetDto> GetGroupedReportTargets(string status = "PENDING", string targetType = "ALL", bool highRiskOnly = false, string q = "");
        TargetReportDetailDto? GetTargetReportDetail(string targetType, int targetId);

        Task<(bool Success, string Message)> BlockJobFromReportsAsync(int jobId, int adminUserId, string adminNote);
        Task<(bool Success, string Message)> BlockCompanyCascadeAsync(int companyId, int adminUserId, string adminNote, bool addBlacklist = true);
        Task<(bool Success, string Message)> DismissTargetReportsAsync(string targetType, int targetId, int adminUserId, string adminNote);

        List<CandidateReportHistoryDto> GetCandidateReports(int userId);
        ReportDashboardDto GetReportDashboard();

        TrustSafetySettingDto GetSettings();
        (bool Success, string Message) UpdateSettings(TrustSafetySettingDto dto, int adminUserId);

        List<EntityBlacklistDto> GetBlacklists(string? type = null, string? q = null);
        (bool Success, string Message) AddBlacklist(string entityType, string entityValue, string reason, int adminUserId);
        (bool Success, string Message) ToggleBlacklist(int id);
        bool IsBlacklisted(string? taxCode, string? email, out string matchedReason);

        // Penalty History & Appeals (Employer + Admin Management)
        List<CompanyPenaltyItemDto> GetCompanyPenalties(int companyId);
        List<PenaltyAppealDto> GetCompanyAppeals(int companyId);
        Task<(bool Success, string Message)> SubmitPenaltyAppealAsync(int companyId, int userId, string targetType, int targetId, string reason, string? evidenceNote);
        List<PenalizedTargetDto> GetPenalizedTargets(string targetType = "ALL", string q = "");
        List<PenaltyAppealDto> GetPenaltyAppeals(string status = "PENDING");
        Task<(bool Success, string Message)> ReviewPenaltyAppealAsync(int appealId, int adminUserId, bool approve, string? adminNote);
    }

    public class TrustSafetyService : ITrustSafetyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEvidenceStorageService _evidenceStorage;
        private readonly IEmailService _emailService;

        private static readonly HashSet<string> PublicEmailDomains = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "gmail.com", "yahoo.com", "outlook.com", "hotmail.com", "icloud.com", "live.com", "yahoo.com.vn"
        };

        private static readonly List<ReportReasonInfo> ReasonCatalog = new List<ReportReasonInfo>
        {
            new ReportReasonInfo { Code = "SCAM_FEES", Label = "Thu phí giữ chỗ / đồng phục / đặt cọc / đào tạo", ShortLabel = "Thu phí / Đặt cọc", IsScamCategory = true, ColorHex = "#e11d48" },
            new ReportReasonInfo { Code = "MLM", Label = "Đa cấp biến tướng / lôi kéo hệ thống", ShortLabel = "Đa cấp biến tướng", IsScamCategory = true, ColorHex = "#be123c" },
            new ReportReasonInfo { Code = "FAKE_IDENTITY", Label = "Mạo danh thương hiệu / Mã số thuế giả", ShortLabel = "Mạo danh / MST giả", IsScamCategory = true, ColorHex = "#dc2626" },
            new ReportReasonInfo { Code = "BAIT_AND_SWITCH", Label = "Treo việc nhẹ lương cao / ép việc trái phép", ShortLabel = "Treo đầu dê bán thịt chó", IsScamCategory = true, ColorHex = "#ea580c" },
            new ReportReasonInfo { Code = "DATA_HARVEST", Label = "Thu thập trái phép CCCD / tài khoản ngân hàng / OTP", ShortLabel = "Thu thập CCCD / OTP", IsScamCategory = true, ColorHex = "#b91c1c" },
            new ReportReasonInfo { Code = "INACCURATE", Label = "Sai lệch thông tin tuyển dụng / tin ảo", ShortLabel = "Sai lệch thông tin", IsScamCategory = false, ColorHex = "#d97706" },
            new ReportReasonInfo { Code = "INAPPROPRIATE", Label = "Nội dung phản cảm / phân biệt đối xử", ShortLabel = "Nội dung phản cảm", IsScamCategory = false, ColorHex = "#9333ea" },
            new ReportReasonInfo { Code = "EXPIRED", Label = "Việc làm đã hết hạn hoặc ngừng nhận hồ sơ", ShortLabel = "Tin đã hết hạn", IsScamCategory = false, ColorHex = "#64748b" },
            new ReportReasonInfo { Code = "OTHER", Label = "Lý do vi phạm khác", ShortLabel = "Lý do khác", IsScamCategory = false, ColorHex = "#475569" }
        };

        public TrustSafetyService(IUnitOfWork unitOfWork, IEvidenceStorageService evidenceStorage, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _evidenceStorage = evidenceStorage;
            _emailService = emailService;
        }

        public IReadOnlyList<ReportReasonInfo> GetReasonCatalog() => ReasonCatalog;

        public string NormalizeReasonCode(string? reasonCode)
        {
            var code = (reasonCode ?? "OTHER").Trim().ToUpperInvariant();
            if (code == "FRAUD" || code == "FEES") return "SCAM_FEES";
            return ReasonCatalog.Any(r => r.Code == code) ? code : "OTHER";
        }

        public string GetReasonLabel(string? reasonCode)
        {
            var norm = NormalizeReasonCode(reasonCode);
            return ReasonCatalog.FirstOrDefault(r => r.Code == norm)?.Label ?? "Lý do vi phạm khác";
        }

        public bool IsScamReason(string? reasonCode)
        {
            var norm = NormalizeReasonCode(reasonCode);
            return ReasonCatalog.FirstOrDefault(r => r.Code == norm)?.IsScamCategory ?? false;
        }

        private TrustSafetySetting GetOrCreateSettingEntity()
        {
            var setting = _unitOfWork.TrustSafetySettings.GetAll().FirstOrDefault();
            if (setting == null)
            {
                setting = new TrustSafetySetting();
                _unitOfWork.TrustSafetySettings.Add(setting);
                _unitOfWork.Complete();
            }
            return setting;
        }

        public TrustSafetySettingDto GetSettings()
        {
            var s = GetOrCreateSettingEntity();
            return new TrustSafetySettingDto
            {
                MinIndependentReports = s.MinIndependentReports,
                MinTrustWeightScore = s.MinTrustWeightScore,
                WindowHours = s.WindowHours,
                MinHighRiskEvidenceReports = s.MinHighRiskEvidenceReports,
                ApplyEligibilityDays = s.ApplyEligibilityDays,
                AlertApplicantsDays = s.AlertApplicantsDays,
                MaxReportsPerDay = s.MaxReportsPerDay,
                AutoQuarantineEnabled = s.AutoQuarantineEnabled,
                HighRiskKeywords = s.HighRiskKeywords ?? "",
                UpdatedAt = s.UpdatedAt
            };
        }

        public (bool Success, string Message) UpdateSettings(TrustSafetySettingDto dto, int adminUserId)
        {
            var s = GetOrCreateSettingEntity();
            s.MinIndependentReports = Math.Max(1, Math.Min(50, dto.MinIndependentReports));
            s.MinTrustWeightScore = Math.Max(1, Math.Min(200, dto.MinTrustWeightScore));
            s.WindowHours = Math.Max(1, Math.Min(720, dto.WindowHours));
            s.MinHighRiskEvidenceReports = Math.Max(1, Math.Min(20, dto.MinHighRiskEvidenceReports));
            s.ApplyEligibilityDays = Math.Max(1, Math.Min(90, dto.ApplyEligibilityDays));
            s.AlertApplicantsDays = Math.Max(1, Math.Min(90, dto.AlertApplicantsDays));
            s.MaxReportsPerDay = Math.Max(1, Math.Min(50, dto.MaxReportsPerDay));
            s.AutoQuarantineEnabled = dto.AutoQuarantineEnabled;
            s.HighRiskKeywords = (dto.HighRiskKeywords ?? "").Trim();
            s.UpdatedByUserId = adminUserId;
            s.UpdatedAt = DateTime.Now;
            _unitOfWork.TrustSafetySettings.Update(s);
            _unitOfWork.Complete();
            return (true, "Đã cập nhật cấu hình ngưỡng Trust & Safety thành công.");
        }

        public Task<ReportEligibilityDto> CheckReportEligibilityAsync(int? userId, string targetType, int targetId)
        {
            var settings = GetOrCreateSettingEntity();
            int days = settings.ApplyEligibilityDays > 0 ? settings.ApplyEligibilityDays : 7;

            if (!userId.HasValue)
            {
                return Task.FromResult(new ReportEligibilityDto
                {
                    CanReport = false,
                    EligibilityDays = days,
                    Message = $"Vui lòng đăng nhập tài khoản Ứng viên (đã ứng tuyển trong {days} ngày gần nhất) để gửi báo cáo vi phạm."
                });
            }

            var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(c => c.UserId == userId.Value && !c.IsDeleted);
            if (candidate == null)
            {
                return Task.FromResult(new ReportEligibilityDto
                {
                    CanReport = false,
                    EligibilityDays = days,
                    Message = "Chỉ tài khoản Ứng viên đã nộp hồ sơ mới có thể gửi báo cáo vi phạm."
                });
            }

            var cutoff = DateTime.Now.AddDays(-days);
            var normType = (targetType ?? "JOB").Trim().ToUpperInvariant();

            if (normType == "COMPANY")
            {
                var companyJobIds = _unitOfWork.Jobs.GetAll()
                    .Where(j => j.CompanyId == targetId && !j.IsDeleted)
                    .Select(j => j.Id)
                    .ToList();

                bool hasAppliedRecently = companyJobIds.Count > 0 && _unitOfWork.Applications.GetAll()
                    .Any(a => a.CandidateId == candidate.Id && companyJobIds.Contains(a.JobId) && a.AppliedAt >= cutoff);

                if (!hasAppliedRecently)
                {
                    return Task.FromResult(new ReportEligibilityDto
                    {
                        CanReport = false,
                        EligibilityDays = days,
                        Message = $"Chỉ ứng viên đã nộp hồ sơ vào ít nhất 1 tin tuyển dụng của doanh nghiệp này trong vòng {days} ngày gần nhất mới được phép báo cáo doanh nghiệp."
                    });
                }

                bool alreadyReported = _unitOfWork.JobReports.GetAll()
                    .Any(r => r.ReporterUserId == userId.Value && r.TargetType == "COMPANY" && r.CompanyId == targetId && r.CreatedAt >= cutoff);
                if (alreadyReported)
                {
                    return Task.FromResult(new ReportEligibilityDto
                    {
                        CanReport = false,
                        EligibilityDays = days,
                        Message = $"Bạn đã gửi báo cáo doanh nghiệp này trong vòng {days} ngày qua. Đội ngũ Trust & Safety đang xử lý."
                    });
                }
            }
            else
            {
                bool hasAppliedRecently = _unitOfWork.Applications.GetAll()
                    .Any(a => a.CandidateId == candidate.Id && a.JobId == targetId && a.AppliedAt >= cutoff);

                if (!hasAppliedRecently)
                {
                    return Task.FromResult(new ReportEligibilityDto
                    {
                        CanReport = false,
                        EligibilityDays = days,
                        Message = $"Chỉ ứng viên đã ứng tuyển vào tin tuyển dụng này trong vòng {days} ngày đầu tính từ ngày nộp hồ sơ mới được phép báo cáo."
                    });
                }

                bool alreadyReported = _unitOfWork.JobReports.GetAll()
                    .Any(r => r.ReporterUserId == userId.Value && r.TargetType == "JOB" && r.JobId == targetId && r.CreatedAt >= cutoff);
                if (alreadyReported)
                {
                    return Task.FromResult(new ReportEligibilityDto
                    {
                        CanReport = false,
                        EligibilityDays = days,
                        Message = $"Bạn đã báo cáo tin tuyển dụng này trong vòng {days} ngày qua."
                    });
                }
            }

            var todayStart = DateTime.Today;
            int todayCount = _unitOfWork.JobReports.GetAll()
                .Count(r => r.ReporterUserId == userId.Value && r.CreatedAt >= todayStart);
            if (todayCount >= settings.MaxReportsPerDay)
            {
                return Task.FromResult(new ReportEligibilityDto
                {
                    CanReport = false,
                    EligibilityDays = days,
                    Message = $"Bạn đã đạt giới hạn {settings.MaxReportsPerDay} báo cáo/ngày. Vui lòng thử lại vào ngày mai."
                });
            }

            return Task.FromResult(new ReportEligibilityDto
            {
                CanReport = true,
                EligibilityDays = days,
                Message = "Bạn đủ điều kiện gửi báo cáo vi phạm."
            });
        }

        public async Task<(bool Success, string Message, bool AutoQuarantined)> SubmitReportAsync(int userId, SubmitReportRequestDto request)
        {
            var normType = (request.TargetType ?? "JOB").Trim().ToUpperInvariant();
            if (normType != "JOB" && normType != "COMPANY") normType = "JOB";

            var eligibility = await CheckReportEligibilityAsync(userId, normType, request.TargetId);
            if (!eligibility.CanReport)
            {
                return (false, eligibility.Message, false);
            }

            int? companyId = null;
            string targetTitle = "";
            Job? jobEntity = null;
            Company? companyEntity = null;

            if (normType == "JOB")
            {
                jobEntity = _unitOfWork.Jobs.GetById(request.TargetId);
                if (jobEntity == null || jobEntity.IsDeleted)
                    return (false, "Tin tuyển dụng không tồn tại hoặc đã bị xóa.", false);
                companyId = jobEntity.CompanyId;
                companyEntity = _unitOfWork.Companies.GetById(jobEntity.CompanyId);
                targetTitle = jobEntity.Title;
            }
            else
            {
                companyEntity = _unitOfWork.Companies.GetById(request.TargetId);
                if (companyEntity == null || companyEntity.IsDeleted)
                    return (false, "Doanh nghiệp không tồn tại hoặc đã bị xóa.", false);
                companyId = companyEntity.Id;
                targetTitle = companyEntity.CompanyName;
            }

            if (string.IsNullOrWhiteSpace(request.Description))
                return (false, "Vui lòng nhập mô tả chi tiết hành vi vi phạm.", false);

            var user = _unitOfWork.Users.GetById(userId);
            var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(c => c.UserId == userId && !c.IsDeleted);
            var settings = GetOrCreateSettingEntity();

            // Validate evidence files (max 5, jpg/png/webp, <= 5MB)
            var validFiles = new List<EvidenceUploadInput>();
            var allowedExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp" };
            foreach (var f in (request.EvidenceFiles ?? new List<EvidenceUploadInput>()).Take(5))
            {
                if (f.Length <= 0) continue;
                var ext = Path.GetExtension(f.FileName ?? "");
                if (!allowedExts.Contains(ext))
                    return (false, $"Định dạng tệp '{f.FileName}' không hợp lệ. Chỉ chấp nhận JPG, PNG, WEBP.", false);
                if (f.Length > 5 * 1024 * 1024)
                    return (false, $"Ảnh '{f.FileName}' vượt quá dung lượng tối đa 5MB.", false);
                validFiles.Add(f);
            }

            // Compute TrustWeight: Candidate applied (+3) + Email verified (+2) else (+1)
            int trustWeight = 3 + (user?.IsEmailVerified == true ? 2 : 1);

            // Keyword red-flag scan
            var keywords = (settings.HighRiskKeywords ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(k => k.Trim().ToLowerInvariant())
                .Where(k => k.Length > 1)
                .Distinct()
                .ToList();

            var textToScan = $"{request.Description} {jobEntity?.Title} {jobEntity?.JobDescription}".ToLowerInvariant();
            var matched = keywords.Where(k => textToScan.Contains(k)).ToList();
            var normReason = NormalizeReasonCode(request.Reason);
            bool isHighRisk = matched.Count > 0 || IsScamReason(normReason);

            var report = new JobReport
            {
                JobId = normType == "JOB" ? request.TargetId : (int?)null,
                TargetType = normType,
                CompanyId = companyId,
                ReporterUserId = userId,
                ReporterEmail = user?.Email ?? "candidate@rms.local",
                ReporterName = candidate?.FullName ?? user?.Email ?? "Ứng viên",
                Reason = normReason,
                Description = request.Description.Trim(),
                SuspectContact = string.IsNullOrWhiteSpace(request.SuspectContact) ? null : request.SuspectContact.Trim(),
                TrustWeight = trustWeight,
                IsHighRisk = isHighRisk,
                MatchedKeywords = matched.Count > 0 ? string.Join(", ", matched.Take(10)) : null,
                Status = "PENDING",
                CreatedAt = DateTime.Now
            };

            _unitOfWork.JobReports.Add(report);
            _unitOfWork.Complete();

            // Upload evidence images to MinIO (bucket recruitment-management-system)
            foreach (var file in validFiles)
            {
                string storedKey;
                try
                {
                    storedKey = await _evidenceStorage.UploadEvidenceAsync(file.Stream, file.FileName, file.ContentType);
                }
                catch (Exception ex)
                {
                    // Log and fallback cleanly if MinIO is unreachable in offline env
                    Console.WriteLine($"[MinIO Evidence Upload Warning] {ex.Message}");
                    var fallbackDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "evidences");
                    Directory.CreateDirectory(fallbackDir);
                    var safeName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var fullPath = Path.Combine(fallbackDir, safeName);
                    if (file.Stream.CanSeek) file.Stream.Position = 0;
                    using (var fs = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.Stream.CopyToAsync(fs);
                    }
                    storedKey = $"local:{safeName}";
                }

                _unitOfWork.ReportEvidences.Add(new ReportEvidence
                {
                    ReportId = report.Id,
                    FileUrl = storedKey,
                    FileName = file.FileName,
                    ContentType = file.ContentType,
                    CreatedAt = DateTime.Now
                });
            }
            _unitOfWork.Complete();

            // Auto-Quarantine check
            bool autoQuarantined = false;
            if (settings.AutoQuarantineEnabled)
            {
                var windowCutoff = DateTime.Now.AddHours(-settings.WindowHours);
                var recentPending = _unitOfWork.JobReports.GetAll()
                    .Where(r => r.Status == "PENDING"
                                && r.CreatedAt >= windowCutoff
                                && r.TargetType == normType
                                && (normType == "JOB" ? r.JobId == request.TargetId : r.CompanyId == request.TargetId))
                    .ToList();

                int distinctUsers = recentPending.Where(r => r.ReporterUserId.HasValue).Select(r => r.ReporterUserId!.Value).Distinct().Count();
                int totalWeight = recentPending.Sum(r => r.TrustWeight);
                var recentIds = recentPending.Select(r => r.Id).ToHashSet();
                var evidenceReportIds = _unitOfWork.ReportEvidences.GetAll()
                    .Where(e => recentIds.Contains(e.ReportId))
                    .Select(e => e.ReportId)
                    .ToHashSet();
                int highRiskWithEvidence = recentPending.Count(r => IsScamReason(r.Reason) && evidenceReportIds.Contains(r.Id));

                if (distinctUsers >= settings.MinIndependentReports
                    || totalWeight >= settings.MinTrustWeightScore
                    || highRiskWithEvidence >= settings.MinHighRiskEvidenceReports)
                {
                    if (normType == "JOB" && jobEntity != null && !string.Equals(jobEntity.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase) && !string.Equals(jobEntity.Status, "UNDER_REVIEW", StringComparison.OrdinalIgnoreCase))
                    {
                        jobEntity.Status = "UNDER_REVIEW";
                        jobEntity.UpdatedAt = DateTime.Now;
                        _unitOfWork.Jobs.Update(jobEntity);
                        autoQuarantined = true;
                    }
                    else if (normType == "COMPANY" && companyEntity != null && !string.Equals(companyEntity.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase) && !string.Equals(companyEntity.Status, "UNDER_REVIEW", StringComparison.OrdinalIgnoreCase))
                    {
                        companyEntity.Status = "UNDER_REVIEW";
                        companyEntity.UpdatedAt = DateTime.Now;
                        _unitOfWork.Companies.Update(companyEntity);
                        autoQuarantined = true;
                    }

                    if (autoQuarantined)
                    {
                        var adminUsers = _unitOfWork.Users.GetAll()
                            .Where(u => !u.IsDeleted && u.Status == "ACTIVE" && (u.IsSuperAdmin || u.IsInternalStaff))
                            .ToList();
                        foreach (var adm in adminUsers)
                        {
                            _unitOfWork.Notifications.Add(new Notification
                            {
                                UserId = adm.Id,
                                Title = "Cảnh báo Auto-Quarantine: Đối tượng bị tạm ẩn!",
                                Content = $"{(normType == "JOB" ? "Tin tuyển dụng" : "Doanh nghiệp")} '{targetTitle}' đã vượt ngưỡng rủi ro ({distinctUsers} báo cáo, trọng số {totalWeight}) và được tạm ẩn để chờ kiểm duyệt.",
                                CreatedAt = DateTime.Now,
                                IsRead = false
                            });
                        }
                        _unitOfWork.Complete();
                    }
                }
            }

            return (true, "Cảm ơn bạn đã gửi phản ánh kèm bằng chứng! Đội ngũ Trust & Safety NexusTalent sẽ xác minh và bảo vệ quyền lợi ứng viên.", autoQuarantined);
        }

        public List<GroupedReportTargetDto> GetGroupedReportTargets(string status = "PENDING", string targetType = "ALL", bool highRiskOnly = false, string q = "")
        {
            var reports = _unitOfWork.JobReports.GetAll().ToList();
            var jobs = _unitOfWork.Jobs.GetAll().ToDictionary(j => j.Id, j => j);
            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id, c => c);
            var evidencesByReport = _unitOfWork.ReportEvidences.GetAll()
                .GroupBy(e => e.ReportId)
                .ToDictionary(g => g.Key, g => g.Count());

            var groups = reports
                .GroupBy(r => new
                {
                    Type = (r.TargetType ?? "JOB").ToUpperInvariant(),
                    TargetId = string.Equals(r.TargetType, "COMPANY", StringComparison.OrdinalIgnoreCase)
                        ? (r.CompanyId ?? 0)
                        : (r.JobId ?? 0)
                })
                .Where(g => g.Key.TargetId > 0)
                .Select(g =>
                {
                    var list = g.OrderByDescending(x => x.CreatedAt).ToList();
                    var first = list.First();
                    Job? job = g.Key.Type == "JOB" && jobs.TryGetValue(g.Key.TargetId, out var jVal) ? jVal : null;
                    int? compId = g.Key.Type == "COMPANY" ? g.Key.TargetId : (job?.CompanyId ?? first.CompanyId);
                    Company? comp = compId.HasValue && companies.TryGetValue(compId.Value, out var cVal) ? cVal : null;

                    string targetStatus = g.Key.Type == "JOB" ? (job?.Status ?? "DELETED") : (comp?.Status ?? "DELETED");
                    int pendingCount = list.Count(x => string.Equals(x.Status, "PENDING", StringComparison.OrdinalIgnoreCase));
                    int resolvedCount = list.Count(x => string.Equals(x.Status, "RESOLVED", StringComparison.OrdinalIgnoreCase));
                    string aggStatus = string.Equals(targetStatus, "UNDER_REVIEW", StringComparison.OrdinalIgnoreCase) && pendingCount > 0
                        ? "UNDER_REVIEW"
                        : pendingCount > 0 ? "PENDING" : (resolvedCount > 0 ? "RESOLVED" : "DISMISSED");

                    var topReason = list.GroupBy(x => NormalizeReasonCode(x.Reason))
                        .OrderByDescending(rg => rg.Count())
                        .First().Key;

                    return new GroupedReportTargetDto
                    {
                        TargetType = g.Key.Type,
                        TargetId = g.Key.TargetId,
                        TargetTitle = g.Key.Type == "JOB" ? (job?.Title ?? $"Tin #{g.Key.TargetId}") : (comp?.CompanyName ?? $"Doanh nghiệp #{g.Key.TargetId}"),
                        CompanyName = comp?.CompanyName ?? "Không rõ",
                        CompanyId = compId,
                        TargetStatus = targetStatus,
                        PendingCount = pendingCount,
                        TotalReportCount = list.Count,
                        TotalTrustWeight = list.Where(x => x.Status == "PENDING").Sum(x => x.TrustWeight),
                        EvidenceCount = list.Sum(x => evidencesByReport.TryGetValue(x.Id, out var cnt) ? cnt : 0),
                        HasHighRisk = list.Any(x => x.IsHighRisk || IsScamReason(x.Reason)),
                        TopReasonCode = topReason,
                        TopReasonLabel = GetReasonLabel(topReason),
                        AggregateStatus = aggStatus,
                        LatestReportAt = list.Max(x => x.CreatedAt)
                    };
                })
                .ToList();

            if (!string.IsNullOrWhiteSpace(targetType) && !string.Equals(targetType, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                groups = groups.Where(x => string.Equals(x.TargetType, targetType, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(status, "PENDING", StringComparison.OrdinalIgnoreCase))
                    groups = groups.Where(x => x.AggregateStatus == "PENDING" || x.AggregateStatus == "UNDER_REVIEW").ToList();
                else
                    groups = groups.Where(x => string.Equals(x.AggregateStatus, status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (highRiskOnly)
            {
                groups = groups.Where(x => x.HasHighRisk).ToList();
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                var query = q.Trim().ToLowerInvariant();
                groups = groups.Where(x =>
                    x.TargetTitle.ToLowerInvariant().Contains(query) ||
                    x.CompanyName.ToLowerInvariant().Contains(query) ||
                    x.TopReasonLabel.ToLowerInvariant().Contains(query)
                ).ToList();
            }

            return groups
                .OrderByDescending(x => x.AggregateStatus == "UNDER_REVIEW")
                .ThenByDescending(x => x.HasHighRisk)
                .ThenByDescending(x => x.TotalTrustWeight)
                .ThenByDescending(x => x.LatestReportAt)
                .ToList();
        }

        public TargetReportDetailDto? GetTargetReportDetail(string targetType, int targetId)
        {
            var normType = (targetType ?? "JOB").Trim().ToUpperInvariant();
            if (normType != "JOB" && normType != "COMPANY") return null;

            Job? job = normType == "JOB" ? _unitOfWork.Jobs.GetById(targetId) : null;
            int? compId = normType == "COMPANY" ? targetId : job?.CompanyId;
            Company? comp = compId.HasValue ? _unitOfWork.Companies.GetById(compId.Value) : null;

            var reports = _unitOfWork.JobReports.GetAll()
                .Where(r => (r.TargetType ?? "JOB").ToUpperInvariant() == normType
                            && (normType == "JOB" ? r.JobId == targetId : r.CompanyId == targetId))
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            if (job == null && comp == null && reports.Count == 0) return null;

            var reportIds = reports.Select(r => r.Id).ToHashSet();
            var evidences = _unitOfWork.ReportEvidences.GetAll()
                .Where(e => reportIds.Contains(e.ReportId))
                .GroupBy(e => e.ReportId)
                .ToDictionary(g => g.Key, g => g.Select(e => new ReportEvidenceDto
                {
                    Id = e.Id,
                    FileName = e.FileName ?? "evidence.png",
                    ContentType = e.ContentType ?? "image/png",
                    CreatedAt = e.CreatedAt
                }).ToList());

            int activeJobs = compId.HasValue
                ? _unitOfWork.Jobs.GetAll().Count(j => j.CompanyId == compId.Value && !j.IsDeleted && j.Status == "PUBLISHED")
                : 0;

            int priorViolations = compId.HasValue
                ? _unitOfWork.JobReports.GetAll().Count(r => r.CompanyId == compId.Value && r.Status == "RESOLVED")
                : 0;

            return new TargetReportDetailDto
            {
                TargetType = normType,
                TargetId = targetId,
                TargetTitle = normType == "JOB" ? (job?.Title ?? $"Tin #{targetId}") : (comp?.CompanyName ?? $"Doanh nghiệp #{targetId}"),
                TargetStatus = normType == "JOB" ? (job?.Status ?? "N/A") : (comp?.Status ?? "N/A"),
                CompanyId = compId,
                CompanyName = comp?.CompanyName ?? "Không rõ",
                CompanyTaxCode = comp?.TaxCode,
                CompanyAddress = comp?.Address,
                CompanyStatus = comp?.Status ?? "N/A",
                ActiveJobCount = activeJobs,
                PriorResolvedViolations = priorViolations,
                PendingCount = reports.Count(r => r.Status == "PENDING"),
                TotalTrustWeight = reports.Where(r => r.Status == "PENDING").Sum(r => r.TrustWeight),
                HasHighRisk = reports.Any(r => r.IsHighRisk || IsScamReason(r.Reason)),
                Reports = reports.Select(r => new ReportDetailEntryDto
                {
                    Id = r.Id,
                    ReporterName = r.ReporterName ?? "Ứng viên",
                    ReporterEmail = r.ReporterEmail,
                    Reason = NormalizeReasonCode(r.Reason),
                    ReasonLabel = GetReasonLabel(r.Reason),
                    IsScamCategory = IsScamReason(r.Reason),
                    Description = r.Description,
                    SuspectContact = r.SuspectContact,
                    TrustWeight = r.TrustWeight,
                    IsHighRisk = r.IsHighRisk,
                    MatchedKeywords = r.MatchedKeywords,
                    Status = r.Status,
                    AdminNote = r.AdminNote,
                    ActionTaken = r.ActionTaken,
                    CreatedAt = r.CreatedAt,
                    ResolvedAt = r.ResolvedAt,
                    Evidences = evidences.TryGetValue(r.Id, out var evs) ? evs : new List<ReportEvidenceDto>()
                }).ToList()
            };
        }

        public async Task<(bool Success, string Message)> BlockJobFromReportsAsync(int jobId, int adminUserId, string adminNote)
        {
            var job = _unitOfWork.Jobs.GetById(jobId);
            if (job == null) return (false, "Không tìm thấy tin tuyển dụng.");
            if (string.Equals(job.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase))
                return (false, "Tin tuyển dụng này đã bị khóa trước đó rồi.");

            var note = string.IsNullOrWhiteSpace(adminNote) ? "Đã xác minh vi phạm quy chế sàn và khóa bài đăng tuyển dụng." : adminNote.Trim();
            job.Status = "BLOCKED";
            job.UpdatedAt = DateTime.Now;
            _unitOfWork.Jobs.Update(job);

            // Deactivate JobPlacements
            var placements = _unitOfWork.JobPlacements.GetAll().Where(p => p.JobId == jobId && p.IsActive).ToList();
            foreach (var p in placements)
            {
                p.IsActive = false;
                _unitOfWork.JobPlacements.Update(p);
            }

            // Mark PENDING reports RESOLVED
            var pendingReports = _unitOfWork.JobReports.GetAll()
                .Where(r => r.TargetType == "JOB" && r.JobId == jobId && r.Status == "PENDING")
                .ToList();
            bool hasScam = pendingReports.Any(r => IsScamReason(r.Reason));
            foreach (var r in pendingReports)
            {
                r.Status = "RESOLVED";
                r.AdminNote = note;
                r.ReviewedByUserId = adminUserId;
                r.ActionTaken = "BLOCK_JOB";
                r.ResolvedAt = DateTime.Now;
                _unitOfWork.JobReports.Update(r);
            }

            // Notify Employer members
            var members = _unitOfWork.CompanyMembers.GetAll().Where(m => m.CompanyId == job.CompanyId).ToList();
            foreach (var m in members)
            {
                _unitOfWork.Notifications.Add(new Notification
                {
                    UserId = m.UserId,
                    Title = "Bài đăng tuyển dụng đã bị khóa do vi phạm!",
                    Content = $"Tin tuyển dụng '{job.Title}' đã bị khóa bởi Đội ngũ Trust & Safety. Lý do: {note}",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                });
            }

            // Notify Reporters
            foreach (var uid in pendingReports.Where(r => r.ReporterUserId.HasValue).Select(r => r.ReporterUserId!.Value).Distinct())
            {
                _unitOfWork.Notifications.Add(new Notification
                {
                    UserId = uid,
                    Title = "Báo cáo vi phạm của bạn đã được xử lý",
                    Content = $"Cảm ơn bạn đã phản ánh! Tin tuyển dụng '{job.Title}' đã được xác minh và khóa khỏi sàn.",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                });
            }

            _unitOfWork.Complete();

            if (hasScam)
            {
                await AlertRecentApplicantsAsync(new[] { job.Id }, job.Title, adminNote);
            }

            return (true, $"Đã khóa tin '{job.Title}', gỡ khỏi Top/Section và xử lý {pendingReports.Count} báo cáo.");
        }

        public async Task<(bool Success, string Message)> BlockCompanyCascadeAsync(int companyId, int adminUserId, string adminNote, bool addBlacklist = true)
        {
            var company = _unitOfWork.Companies.GetById(companyId);
            if (company == null) return (false, "Không tìm thấy doanh nghiệp.");
            if (string.Equals(company.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase))
                return (false, "Doanh nghiệp này đã bị khóa trước đó rồi.");

            var note = string.IsNullOrWhiteSpace(adminNote)
                ? "Doanh nghiệp vi phạm nghiêm trọng (lừa đảo / đa cấp / thu phí trái phép). Đã khóa toàn bộ hệ thống và đưa vào Blacklist."
                : adminNote.Trim();

            company.Status = "BLOCKED";
            company.UpdatedAt = DateTime.Now;
            _unitOfWork.Companies.Update(company);

            // Cascade block all company jobs
            var companyJobs = _unitOfWork.Jobs.GetAll().Where(j => j.CompanyId == companyId && !j.IsDeleted).ToList();
            var jobIds = companyJobs.Select(j => j.Id).ToList();
            foreach (var j in companyJobs)
            {
                j.Status = "BLOCKED";
                j.UpdatedAt = DateTime.Now;
                _unitOfWork.Jobs.Update(j);
            }

            // Deactivate CompanyPlacements & JobPlacements
            foreach (var cp in _unitOfWork.CompanyPlacements.GetAll().Where(p => p.CompanyId == companyId && p.IsActive).ToList())
            {
                cp.IsActive = false;
                _unitOfWork.CompanyPlacements.Update(cp);
            }
            if (jobIds.Count > 0)
            {
                foreach (var jp in _unitOfWork.JobPlacements.GetAll().Where(p => jobIds.Contains(p.JobId) && p.IsActive).ToList())
                {
                    jp.IsActive = false;
                    _unitOfWork.JobPlacements.Update(jp);
                }
            }

            // Cancel active subscriptions
            foreach (var sub in _unitOfWork.CompanySubscriptions.GetAll().Where(s => s.CompanyId == companyId && s.Status == "ACTIVE").ToList())
            {
                sub.Status = "CANCELLED";
                _unitOfWork.CompanySubscriptions.Update(sub);
            }

            // Resolve all pending reports for this company or its jobs
            var pendingReports = _unitOfWork.JobReports.GetAll()
                .Where(r => r.Status == "PENDING" && (r.CompanyId == companyId || (r.JobId.HasValue && jobIds.Contains(r.JobId.Value))))
                .ToList();
            foreach (var r in pendingReports)
            {
                r.Status = "RESOLVED";
                r.AdminNote = note;
                r.ReviewedByUserId = adminUserId;
                r.ActionTaken = "BLOCK_COMPANY_BLACKLIST";
                r.ResolvedAt = DateTime.Now;
                _unitOfWork.JobReports.Update(r);
            }

            // Add Blacklist entries
            if (addBlacklist)
            {
                if (!string.IsNullOrWhiteSpace(company.TaxCode))
                {
                    AddBlacklistIfNotExists("TAX_CODE", company.TaxCode.Trim(), note, companyId, adminUserId);
                }

                var members = _unitOfWork.CompanyMembers.GetAll().Where(m => m.CompanyId == companyId).ToList();
                var memberUserIds = members.Select(m => m.UserId).ToHashSet();
                foreach (var u in _unitOfWork.Users.GetAll().Where(u => memberUserIds.Contains(u.Id)).ToList())
                {
                    if (!string.IsNullOrWhiteSpace(u.Email) && u.Email.Contains('@'))
                    {
                        var domain = u.Email.Split('@').Last().Trim().ToLowerInvariant();
                        if (!PublicEmailDomains.Contains(domain))
                        {
                            AddBlacklistIfNotExists("EMAIL_DOMAIN", domain, note, companyId, adminUserId);
                        }
                    }
                }

                foreach (var contact in pendingReports.Where(r => !string.IsNullOrWhiteSpace(r.SuspectContact)).Select(r => r.SuspectContact!.Trim()).Distinct())
                {
                    AddBlacklistIfNotExists("PHONE_ZALO", contact, note, companyId, adminUserId);
                }
            }

            // Notify reporters
            foreach (var uid in pendingReports.Where(r => r.ReporterUserId.HasValue).Select(r => r.ReporterUserId!.Value).Distinct())
            {
                _unitOfWork.Notifications.Add(new Notification
                {
                    UserId = uid,
                    Title = "Cảm ơn bạn đã báo cáo doanh nghiệp vi phạm",
                    Content = $"Doanh nghiệp '{company.CompanyName}' đã bị khóa toàn hệ thống và đưa vào danh sách đen bảo vệ ứng viên.",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                });
            }

            _unitOfWork.Complete();

            if (jobIds.Count > 0)
            {
                await AlertRecentApplicantsAsync(jobIds, company.CompanyName, note);
            }

            return (true, $"Đã khóa toàn bộ doanh nghiệp '{company.CompanyName}' ({companyJobs.Count} tin tuyển dụng), gỡ gói dịch vụ/đề xuất và cập nhật Blacklist.");
        }

        public Task<(bool Success, string Message)> DismissTargetReportsAsync(string targetType, int targetId, int adminUserId, string adminNote)
        {
            var normType = (targetType ?? "JOB").Trim().ToUpperInvariant();
            var note = string.IsNullOrWhiteSpace(adminNote) ? "Báo cáo chưa đủ căn cứ xác định vi phạm." : adminNote.Trim();

            var pendingReports = _unitOfWork.JobReports.GetAll()
                .Where(r => r.Status == "PENDING"
                            && (r.TargetType ?? "JOB").ToUpperInvariant() == normType
                            && (normType == "JOB" ? r.JobId == targetId : r.CompanyId == targetId))
                .ToList();

            foreach (var r in pendingReports)
            {
                r.Status = "DISMISSED";
                r.AdminNote = note;
                r.ReviewedByUserId = adminUserId;
                r.ActionTaken = "DISMISSED";
                r.ResolvedAt = DateTime.Now;
                _unitOfWork.JobReports.Update(r);
            }

            // Restore UNDER_REVIEW target if needed
            if (normType == "JOB")
            {
                var job = _unitOfWork.Jobs.GetById(targetId);
                if (job != null && string.Equals(job.Status, "UNDER_REVIEW", StringComparison.OrdinalIgnoreCase))
                {
                    job.Status = "PUBLISHED";
                    job.UpdatedAt = DateTime.Now;
                    _unitOfWork.Jobs.Update(job);
                }
            }
            else if (normType == "COMPANY")
            {
                var comp = _unitOfWork.Companies.GetById(targetId);
                if (comp != null && string.Equals(comp.Status, "UNDER_REVIEW", StringComparison.OrdinalIgnoreCase))
                {
                    comp.Status = "APPROVED";
                    comp.UpdatedAt = DateTime.Now;
                    _unitOfWork.Companies.Update(comp);
                }
            }

            _unitOfWork.Complete();
            return Task.FromResult((true, $"Đã bác bỏ {pendingReports.Count} báo cáo và khôi phục trạng thái bình thường (nếu đang tạm ẩn)."));
        }

        private async Task AlertRecentApplicantsAsync(IEnumerable<int> jobIds, string targetLabel, string note)
        {
            var settings = GetOrCreateSettingEntity();
            int alertDays = settings.AlertApplicantsDays > 0 ? settings.AlertApplicantsDays : 7;
            var cutoff = DateTime.Now.AddDays(-alertDays);
            var idList = jobIds.ToList();
            if (idList.Count == 0) return;

            var candidateIds = _unitOfWork.Applications.GetAll()
                .Where(a => idList.Contains(a.JobId) && a.AppliedAt >= cutoff)
                .Select(a => a.CandidateId)
                .Distinct()
                .ToList();

            if (candidateIds.Count == 0) return;

            var candidates = _unitOfWork.Candidates.GetAll()
                .Where(c => candidateIds.Contains(c.Id) && !c.IsDeleted)
                .ToList();
            var userIds = candidates.Select(c => c.UserId).ToHashSet();
            var users = _unitOfWork.Users.GetAll().Where(u => userIds.Contains(u.Id) && !u.IsDeleted).ToList();

            foreach (var u in users)
            {
                _unitOfWork.Notifications.Add(new Notification
                {
                    UserId = u.Id,
                    Title = "Cảnh báo an toàn khẩn từ NexusTalent",
                    Content = $"Cảnh báo: '{targetLabel}' mà bạn đã ứng tuyển trong {alertDays} ngày qua vừa bị khóa do dấu hiệu lừa đảo/thu phí trái phép. Tuyệt đối KHÔNG chuyển khoản đặt cọc, KHÔNG cung cấp CCCD/OTP.",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                });
            }
            _unitOfWork.Complete();

            foreach (var u in users.Where(x => !string.IsNullOrWhiteSpace(x.Email)))
            {
                try
                {
                    var body = $@"
                        <div style='font-family:Arial,sans-serif;max-width:600px;margin:0 auto;padding:20px;border:1px solid #fecdd3;border-radius:12px;background:#fff1f2;'>
                            <h2 style='color:#be123c;margin-top:0;'>⚠️ Cảnh báo An toàn Ứng viên</h2>
                            <p>Chào bạn,</p>
                            <p>Hệ thống <strong>NexusTalent Trust &amp; Safety</strong> vừa khóa <strong>{System.Net.WebUtility.HtmlEncode(targetLabel)}</strong> mà bạn đã nộp hồ sơ trong {alertDays} ngày qua do phát hiện dấu hiệu vi phạm (thu phí trái phép / lừa đảo / đa cấp).</p>
                            <div style='background:#fff;padding:12px 16px;border-radius:8px;border-left:4px solid #e11d48;margin:16px 0;'>
                                <strong>Khuyến cáo khẩn:</strong><br/>
                                • Tuyệt đối <strong>KHÔNG</strong> chuyển tiền đặt cọc, phí hồ sơ, phí đồng phục.<br/>
                                • <strong>KHÔNG</strong> cung cấp ảnh CCCD, mã OTP hoặc thông tin ngân hàng qua Zalo/Telegram.<br/>
                                • Ngừng tương tác ngay lập tức nếu nhận được yêu cầu đóng phí.
                            </div>
                            <p style='font-size:12px;color:#64748b;'>Ghi chú kiểm duyệt: {System.Net.WebUtility.HtmlEncode(note)}</p>
                        </div>";
                    await _emailService.SendEmailAsync(u.Email, $"[NexusTalent] Cảnh báo khẩn về '{targetLabel}' bạn đã ứng tuyển", body);
                }
                catch
                {
                    // Do not fail moderation flow if SMTP fails
                }
            }
        }

        private void AddBlacklistIfNotExists(string entityType, string entityValue, string reason, int? sourceCompanyId, int adminUserId)
        {
            var val = entityValue.Trim();
            bool exists = _unitOfWork.EntityBlacklists.GetAll()
                .Any(b => b.IsActive && b.EntityType == entityType && b.EntityValue.ToLower() == val.ToLower());
            if (!exists)
            {
                _unitOfWork.EntityBlacklists.Add(new EntityBlacklist
                {
                    EntityType = entityType,
                    EntityValue = val,
                    Reason = reason.Length > 480 ? reason.Substring(0, 480) : reason,
                    SourceCompanyId = sourceCompanyId,
                    CreatedByUserId = adminUserId,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                });
            }
        }

        public List<CandidateReportHistoryDto> GetCandidateReports(int userId)
        {
            var reports = _unitOfWork.JobReports.GetAll()
                .Where(r => r.ReporterUserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            var jobs = _unitOfWork.Jobs.GetAll().ToDictionary(j => j.Id, j => j);
            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id, c => c);
            var evCounts = _unitOfWork.ReportEvidences.GetAll()
                .GroupBy(e => e.ReportId)
                .ToDictionary(g => g.Key, g => g.Count());

            return reports.Select(r =>
            {
                var type = (r.TargetType ?? "JOB").ToUpperInvariant();
                Job? j = r.JobId.HasValue && jobs.TryGetValue(r.JobId.Value, out var jv) ? jv : null;
                int? cid = r.CompanyId ?? j?.CompanyId;
                Company? c = cid.HasValue && companies.TryGetValue(cid.Value, out var cv) ? cv : null;

                return new CandidateReportHistoryDto
                {
                    Id = r.Id,
                    TargetType = type,
                    TargetId = type == "COMPANY" ? (cid ?? 0) : (r.JobId ?? 0),
                    TargetTitle = type == "COMPANY" ? (c?.CompanyName ?? "Doanh nghiệp") : (j?.Title ?? "Tin tuyển dụng"),
                    CompanyName = c?.CompanyName ?? "Không rõ",
                    Reason = NormalizeReasonCode(r.Reason),
                    ReasonLabel = GetReasonLabel(r.Reason),
                    Description = r.Description,
                    Status = r.Status,
                    TargetStatus = type == "COMPANY" ? (c?.Status ?? "N/A") : (j?.Status ?? "N/A"),
                    AdminNote = r.AdminNote,
                    EvidenceCount = evCounts.TryGetValue(r.Id, out var cnt) ? cnt : 0,
                    CreatedAt = r.CreatedAt,
                    ResolvedAt = r.ResolvedAt
                };
            }).ToList();
        }

        public ReportDashboardDto GetReportDashboard()
        {
            var reports = _unitOfWork.JobReports.GetAll().ToList();
            var jobs = _unitOfWork.Jobs.GetAll().Where(j => !j.IsDeleted).ToList();
            var companies = _unitOfWork.Companies.GetAll().Where(c => !c.IsDeleted).ToList();

            int total = reports.Count;
            int pending = reports.Count(r => r.Status == "PENDING");
            int resolved = reports.Count(r => r.Status == "RESOLVED");
            int dismissed = reports.Count(r => r.Status == "DISMISSED");
            int handled = resolved + dismissed;

            var reasonStats = ReasonCatalog.Select(rc =>
            {
                var matched = reports.Where(r => NormalizeReasonCode(r.Reason) == rc.Code).ToList();
                return new ReportReasonStatDto
                {
                    Code = rc.Code,
                    Label = rc.Label,
                    ShortLabel = rc.ShortLabel,
                    IsScamCategory = rc.IsScamCategory,
                    ColorHex = rc.ColorHex,
                    TotalCount = matched.Count,
                    PendingCount = matched.Count(r => r.Status == "PENDING"),
                    ResolvedCount = matched.Count(r => r.Status == "RESOLVED")
                };
            }).ToList();

            var today = DateTime.Today;
            var dailyTrends = Enumerable.Range(0, 14)
                .Select(i => today.AddDays(-13 + i))
                .Select(d =>
                {
                    var dayReports = reports.Where(r => r.CreatedAt.Date == d).ToList();
                    return new ReportDailyTrendDto
                    {
                        DateLabel = d.ToString("dd/MM"),
                        TotalReports = dayReports.Count,
                        ScamReports = dayReports.Count(r => IsScamReason(r.Reason)),
                        ResolvedReports = reports.Count(r => r.ResolvedAt.HasValue && r.ResolvedAt.Value.Date == d)
                    };
                }).ToList();

            var priorityTargets = GetGroupedReportTargets("PENDING", "ALL", false, "").Take(8).ToList();

            return new ReportDashboardDto
            {
                TotalReports = total,
                PendingReports = pending,
                UnderReviewTargets = jobs.Count(j => j.Status == "UNDER_REVIEW") + companies.Count(c => c.Status == "UNDER_REVIEW"),
                ResolvedReports = resolved,
                DismissedReports = dismissed,
                ScamCategoryCount = reports.Count(r => IsScamReason(r.Reason)),
                HighRiskCount = reports.Count(r => r.IsHighRisk),
                ActiveBlacklistCount = _unitOfWork.EntityBlacklists.GetAll().Count(b => b.IsActive),
                ResolutionRatePercent = total > 0 ? Math.Round(handled * 100.0 / total, 1) : 0,
                ReasonStats = reasonStats,
                DailyTrends = dailyTrends,
                PriorityTargets = priorityTargets
            };
        }

        public List<EntityBlacklistDto> GetBlacklists(string? type = null, string? q = null)
        {
            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id, c => c.CompanyName);
            var list = _unitOfWork.EntityBlacklists.GetAll()
                .OrderByDescending(b => b.IsActive)
                .ThenByDescending(b => b.CreatedAt)
                .Select(b => new EntityBlacklistDto
                {
                    Id = b.Id,
                    EntityType = b.EntityType,
                    EntityValue = b.EntityValue,
                    Reason = b.Reason,
                    SourceCompanyId = b.SourceCompanyId,
                    SourceCompanyName = b.SourceCompanyId.HasValue && companies.TryGetValue(b.SourceCompanyId.Value, out var name) ? name : null,
                    IsActive = b.IsActive,
                    CreatedAt = b.CreatedAt
                }).ToList();

            if (!string.IsNullOrWhiteSpace(type) && !string.Equals(type, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(b => string.Equals(b.EntityType, type, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(q))
            {
                var query = q.Trim().ToLowerInvariant();
                list = list.Where(b => b.EntityValue.ToLowerInvariant().Contains(query) || (b.Reason?.ToLowerInvariant().Contains(query) ?? false)).ToList();
            }
            return list;
        }

        public (bool Success, string Message) AddBlacklist(string entityType, string entityValue, string reason, int adminUserId)
        {
            if (string.IsNullOrWhiteSpace(entityValue))
                return (false, "Giá trị đưa vào Blacklist không được để trống.");

            var type = (entityType ?? "TAX_CODE").Trim().ToUpperInvariant();
            AddBlacklistIfNotExists(type, entityValue.Trim(), string.IsNullOrWhiteSpace(reason) ? "Quản trị viên thêm thủ công vào Blacklist" : reason.Trim(), null, adminUserId);
            _unitOfWork.Complete();
            return (true, $"Đã thêm '{entityValue.Trim()}' vào danh sách đen.");
        }

        public (bool Success, string Message) ToggleBlacklist(int id)
        {
            var item = _unitOfWork.EntityBlacklists.GetById(id);
            if (item == null) return (false, "Không tìm thấy mục Blacklist.");
            item.IsActive = !item.IsActive;
            _unitOfWork.EntityBlacklists.Update(item);
            _unitOfWork.Complete();
            return (true, item.IsActive ? "Đã kích hoạt lại mục Blacklist." : "Đã gỡ hiệu lực mục Blacklist.");
        }

        public bool IsBlacklisted(string? taxCode, string? email, out string matchedReason)
        {
            matchedReason = "";
            var active = _unitOfWork.EntityBlacklists.GetAll().Where(b => b.IsActive).ToList();

            if (!string.IsNullOrWhiteSpace(taxCode))
            {
                var tax = taxCode.Trim().ToLowerInvariant();
                var hit = active.FirstOrDefault(b => b.EntityType == "TAX_CODE" && b.EntityValue.Trim().ToLowerInvariant() == tax);
                if (hit != null)
                {
                    matchedReason = "Mã số thuế này nằm trong danh sách đen (Blacklist) do vi phạm lừa đảo/quy chế sàn.";
                    return true;
                }
            }

            if (!string.IsNullOrWhiteSpace(email) && email.Contains('@'))
            {
                var normEmail = email.Trim().ToLowerInvariant();
                var domain = normEmail.Split('@').Last().Trim().ToLowerInvariant();
                var hit = active.FirstOrDefault(b =>
                {
                    if (string.IsNullOrWhiteSpace(b.EntityValue)) return false;
                    var val = b.EntityValue.Trim().ToLowerInvariant();
                    if (b.EntityType == "EMAIL" || (b.EntityType == "EMAIL_DOMAIN" && val.Contains("@")))
                        return val == normEmail;
                    if (b.EntityType == "EMAIL_DOMAIN")
                        return !PublicEmailDomains.Contains(domain) && val == domain;
                    return false;
                });
                if (hit != null)
                {
                    matchedReason = $"Email hoặc tên miền '{domain}' đã bị đưa vào danh sách đen (Blacklist) trên hệ thống.";
                    return true;
                }
            }

            return false;
        }

        public List<CompanyPenaltyItemDto> GetCompanyPenalties(int companyId)
        {
            var company = _unitOfWork.Companies.GetById(companyId);
            if (company == null) return new List<CompanyPenaltyItemDto>();

            var jobs = _unitOfWork.Jobs.GetAll()
                .Where(j => j.CompanyId == companyId && !j.IsDeleted)
                .ToDictionary(j => j.Id);
            var jobIds = jobs.Keys.ToHashSet();

            var penalizedReports = _unitOfWork.JobReports.GetAll()
                .Where(r => r.Status == "RESOLVED"
                            && (r.ActionTaken == "BLOCK_JOB" || r.ActionTaken == "BLOCK_COMPANY_CASCADE")
                            && (r.CompanyId == companyId || (r.JobId.HasValue && jobIds.Contains(r.JobId.Value))))
                .OrderByDescending(r => r.ResolvedAt ?? r.CreatedAt)
                .ToList();

            var appeals = _unitOfWork.PenaltyAppeals.GetAll()
                .Where(a => a.CompanyId == companyId)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            var result = new List<CompanyPenaltyItemDto>();

            // Blocked/penalized company entry
            var compReports = penalizedReports.Where(r => (r.TargetType ?? "").ToUpperInvariant() == "COMPANY" || r.ActionTaken == "BLOCK_COMPANY_CASCADE").ToList();
            if (string.Equals(company.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase) || compReports.Any())
            {
                var latest = compReports.FirstOrDefault();
                var latestAppeal = appeals.FirstOrDefault(a => a.TargetType == "COMPANY" && a.TargetId == companyId);
                result.Add(new CompanyPenaltyItemDto
                {
                    TargetType = "COMPANY",
                    TargetId = companyId,
                    TargetTitle = company.CompanyName,
                    TargetStatus = company.Status ?? "ACTIVE",
                    ActionTaken = latest?.ActionTaken ?? "BLOCK_COMPANY_CASCADE",
                    AdminNote = latest?.AdminNote ?? "Doanh nghiệp bị khóa do vi phạm quy chế sàn.",
                    PenalizedAt = latest?.ResolvedAt ?? company.UpdatedAt,
                    ReportCount = compReports.Count,
                    LatestReasonLabel = latest != null ? GetReasonLabel(latest.Reason) : "Vi phạm quy chế sàn",
                    HasPendingAppeal = appeals.Any(a => a.TargetType == "COMPANY" && a.TargetId == companyId && a.Status == "PENDING"),
                    LatestAppealStatus = latestAppeal?.Status,
                    LatestAppealAdminNote = latestAppeal?.AdminNote
                });
            }

            // Blocked/penalized jobs
            var jobGroups = penalizedReports
                .Where(r => r.JobId.HasValue && r.ActionTaken == "BLOCK_JOB")
                .GroupBy(r => r.JobId!.Value);

            var seenJobIds = new HashSet<int>();
            foreach (var grp in jobGroups)
            {
                seenJobIds.Add(grp.Key);
                jobs.TryGetValue(grp.Key, out var j);
                var latest = grp.OrderByDescending(r => r.ResolvedAt ?? r.CreatedAt).First();
                var latestAppeal = appeals.FirstOrDefault(a => a.TargetType == "JOB" && a.TargetId == grp.Key);
                result.Add(new CompanyPenaltyItemDto
                {
                    TargetType = "JOB",
                    TargetId = grp.Key,
                    TargetTitle = j?.Title ?? $"Tin tuyển dụng #{grp.Key}",
                    TargetStatus = j?.Status ?? "BLOCKED",
                    ActionTaken = latest.ActionTaken ?? "BLOCK_JOB",
                    AdminNote = latest.AdminNote ?? "Tin tuyển dụng bị khóa do vi phạm.",
                    PenalizedAt = latest.ResolvedAt ?? latest.CreatedAt,
                    ReportCount = grp.Count(),
                    LatestReasonLabel = GetReasonLabel(latest.Reason),
                    HasPendingAppeal = appeals.Any(a => a.TargetType == "JOB" && a.TargetId == grp.Key && a.Status == "PENDING"),
                    LatestAppealStatus = latestAppeal?.Status,
                    LatestAppealAdminNote = latestAppeal?.AdminNote
                });
            }

            // Include any blocked jobs that might have been blocked directly without JobReport
            foreach (var j in jobs.Values.Where(x => string.Equals(x.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase) && !seenJobIds.Contains(x.Id)))
            {
                var latestAppeal = appeals.FirstOrDefault(a => a.TargetType == "JOB" && a.TargetId == j.Id);
                result.Add(new CompanyPenaltyItemDto
                {
                    TargetType = "JOB",
                    TargetId = j.Id,
                    TargetTitle = j.Title,
                    TargetStatus = j.Status,
                    ActionTaken = "BLOCK_JOB",
                    AdminNote = "Tin tuyển dụng đang bị khóa bởi Quản trị viên.",
                    PenalizedAt = j.UpdatedAt,
                    ReportCount = 0,
                    LatestReasonLabel = "Vi phạm quy chế",
                    HasPendingAppeal = appeals.Any(a => a.TargetType == "JOB" && a.TargetId == j.Id && a.Status == "PENDING"),
                    LatestAppealStatus = latestAppeal?.Status,
                    LatestAppealAdminNote = latestAppeal?.AdminNote
                });
            }

            return result.OrderByDescending(x => x.PenalizedAt).ToList();
        }

        public List<PenaltyAppealDto> GetCompanyAppeals(int companyId)
        {
            var company = _unitOfWork.Companies.GetById(companyId);
            var jobs = _unitOfWork.Jobs.GetAll().Where(j => j.CompanyId == companyId).ToDictionary(j => j.Id, j => j.Title);
            var users = _unitOfWork.Users.GetAll().ToDictionary(u => u.Id, u => u.Email);

            return _unitOfWork.PenaltyAppeals.GetAll()
                .Where(a => a.CompanyId == companyId)
                .OrderByDescending(a => a.CreatedAt)
                .ToList()
                .Select(a => new PenaltyAppealDto
                {
                    Id = a.Id,
                    CompanyId = a.CompanyId,
                    CompanyName = company?.CompanyName ?? $"Doanh nghiệp #{a.CompanyId}",
                    TargetType = a.TargetType,
                    TargetId = a.TargetId,
                    TargetTitle = a.TargetType == "COMPANY"
                        ? (company?.CompanyName ?? $"Doanh nghiệp #{a.TargetId}")
                        : (jobs.TryGetValue(a.TargetId, out var jt) ? jt : $"Tin #{a.TargetId}"),
                    SubmittedByName = users.TryGetValue(a.SubmittedByUserId, out var ue) ? ue : "Thành viên NTD",
                    Reason = a.Reason,
                    EvidenceNote = a.EvidenceNote,
                    Status = a.Status,
                    AdminNote = a.AdminNote,
                    CreatedAt = a.CreatedAt,
                    ReviewedAt = a.ReviewedAt
                }).ToList();
        }

        public Task<(bool Success, string Message)> SubmitPenaltyAppealAsync(int companyId, int userId, string targetType, int targetId, string reason, string? evidenceNote)
        {
            var normType = (targetType ?? "JOB").Trim().ToUpperInvariant();
            if (normType != "JOB" && normType != "COMPANY")
                return Task.FromResult((false, "Loại đối tượng kháng cáo không hợp lệ."));

            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 10)
                return Task.FromResult((false, "Vui lòng nhập lý do kháng cáo chi tiết (tối thiểu 10 ký tự)."));

            if (normType == "COMPANY" && targetId != companyId)
                return Task.FromResult((false, "Bạn không có quyền kháng cáo cho doanh nghiệp khác."));

            if (normType == "JOB")
            {
                var job = _unitOfWork.Jobs.GetById(targetId);
                if (job == null || job.CompanyId != companyId)
                    return Task.FromResult((false, "Không tìm thấy tin tuyển dụng thuộc doanh nghiệp của bạn."));
            }

            var hasPending = _unitOfWork.PenaltyAppeals.GetAll()
                .Any(a => a.CompanyId == companyId && a.TargetType == normType && a.TargetId == targetId && a.Status == "PENDING");
            if (hasPending)
                return Task.FromResult((false, "Bạn đã gửi kháng cáo cho đối tượng này và đang chờ Admin xem xét."));

            var appeal = new PenaltyAppeal
            {
                CompanyId = companyId,
                TargetType = normType,
                TargetId = targetId,
                SubmittedByUserId = userId,
                Reason = reason.Trim(),
                EvidenceNote = string.IsNullOrWhiteSpace(evidenceNote) ? null : evidenceNote.Trim(),
                Status = "PENDING",
                CreatedAt = DateTime.Now
            };
            _unitOfWork.PenaltyAppeals.Add(appeal);
            _unitOfWork.Complete();

            return Task.FromResult((true, "Đã gửi đơn kháng cáo thành công. Đội ngũ Trust & Safety sẽ xem xét và phản hồi sớm."));
        }

        public List<PenalizedTargetDto> GetPenalizedTargets(string targetType = "ALL", string q = "")
        {
            var normType = (targetType ?? "ALL").Trim().ToUpperInvariant();
            var keyword = (q ?? "").Trim().ToLowerInvariant();
            var companies = _unitOfWork.Companies.GetAll().Where(c => !c.IsDeleted).ToDictionary(c => c.Id);
            var reports = _unitOfWork.JobReports.GetAll()
                .Where(r => r.Status == "RESOLVED" && (r.ActionTaken == "BLOCK_JOB" || r.ActionTaken == "BLOCK_COMPANY_CASCADE"))
                .ToList();

            var list = new List<PenalizedTargetDto>();

            if (normType == "ALL" || normType == "COMPANY")
            {
                foreach (var c in companies.Values.Where(c => string.Equals(c.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase)))
                {
                    var compReps = reports.Where(r => r.CompanyId == c.Id && r.ActionTaken == "BLOCK_COMPANY_CASCADE").OrderByDescending(r => r.ResolvedAt ?? r.CreatedAt).ToList();
                    var latest = compReps.FirstOrDefault();
                    list.Add(new PenalizedTargetDto
                    {
                        TargetType = "COMPANY",
                        TargetId = c.Id,
                        TargetTitle = c.CompanyName,
                        CompanyId = c.Id,
                        CompanyName = c.CompanyName,
                        CompanyTaxCode = c.TaxCode,
                        Status = c.Status,
                        LatestAdminNote = latest?.AdminNote,
                        ActionTaken = latest?.ActionTaken ?? "BLOCK_COMPANY_CASCADE",
                        ResolvedReportCount = compReps.Count,
                        UpdatedAt = latest?.ResolvedAt ?? c.UpdatedAt
                    });
                }
            }

            if (normType == "ALL" || normType == "JOB")
            {
                var blockedJobs = _unitOfWork.Jobs.GetAll()
                    .Where(j => !j.IsDeleted && string.Equals(j.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var j in blockedJobs)
                {
                    companies.TryGetValue(j.CompanyId, out var comp);
                    var jobReps = reports.Where(r => r.JobId == j.Id).OrderByDescending(r => r.ResolvedAt ?? r.CreatedAt).ToList();
                    var latest = jobReps.FirstOrDefault();
                    list.Add(new PenalizedTargetDto
                    {
                        TargetType = "JOB",
                        TargetId = j.Id,
                        TargetTitle = j.Title,
                        CompanyId = j.CompanyId,
                        CompanyName = comp?.CompanyName ?? "N/A",
                        CompanyTaxCode = comp?.TaxCode,
                        Status = j.Status,
                        LatestAdminNote = latest?.AdminNote,
                        ActionTaken = latest?.ActionTaken ?? "BLOCK_JOB",
                        ResolvedReportCount = jobReps.Count,
                        UpdatedAt = latest?.ResolvedAt ?? j.UpdatedAt
                    });
                }
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x =>
                    (x.TargetTitle ?? "").ToLowerInvariant().Contains(keyword)
                    || (x.CompanyName ?? "").ToLowerInvariant().Contains(keyword)
                    || (x.CompanyTaxCode ?? "").ToLowerInvariant().Contains(keyword)).ToList();
            }

            return list.OrderByDescending(x => x.UpdatedAt).ToList();
        }

        public List<PenaltyAppealDto> GetPenaltyAppeals(string status = "PENDING")
        {
            var normStatus = (status ?? "PENDING").Trim().ToUpperInvariant();
            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id, c => c.CompanyName);
            var jobs = _unitOfWork.Jobs.GetAll().ToDictionary(j => j.Id, j => j.Title);
            var users = _unitOfWork.Users.GetAll().ToDictionary(u => u.Id, u => u.Email);

            var query = _unitOfWork.PenaltyAppeals.GetAll().ToList();
            if (normStatus != "ALL")
            {
                query = query.Where(a => string.Equals(a.Status, normStatus, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            return query.OrderByDescending(a => a.CreatedAt).Select(a => new PenaltyAppealDto
            {
                Id = a.Id,
                CompanyId = a.CompanyId,
                CompanyName = companies.TryGetValue(a.CompanyId, out var cn) ? cn : $"Doanh nghiệp #{a.CompanyId}",
                TargetType = a.TargetType,
                TargetId = a.TargetId,
                TargetTitle = a.TargetType == "COMPANY"
                    ? (companies.TryGetValue(a.TargetId, out var cn2) ? cn2 : $"Doanh nghiệp #{a.TargetId}")
                    : (jobs.TryGetValue(a.TargetId, out var jt) ? jt : $"Tin #{a.TargetId}"),
                SubmittedByName = users.TryGetValue(a.SubmittedByUserId, out var ue) ? ue : "Thành viên NTD",
                Reason = a.Reason,
                EvidenceNote = a.EvidenceNote,
                Status = a.Status,
                AdminNote = a.AdminNote,
                CreatedAt = a.CreatedAt,
                ReviewedAt = a.ReviewedAt
            }).ToList();
        }

        public Task<(bool Success, string Message)> ReviewPenaltyAppealAsync(int appealId, int adminUserId, bool approve, string? adminNote)
        {
            var appeal = _unitOfWork.PenaltyAppeals.GetById(appealId);
            if (appeal == null) return Task.FromResult((false, "Không tìm thấy đơn kháng cáo."));
            if (appeal.Status != "PENDING") return Task.FromResult((false, "Đơn kháng cáo này đã được xử lý trước đó."));

            var note = string.IsNullOrWhiteSpace(adminNote)
                ? (approve ? "Chấp nhận kháng cáo và khôi phục trạng thái hoạt động." : "Kháng cáo chưa đủ căn cứ để gỡ án phạt.")
                : adminNote.Trim();

            appeal.Status = approve ? "APPROVED" : "REJECTED";
            appeal.AdminNote = note;
            appeal.ReviewedByUserId = adminUserId;
            appeal.ReviewedAt = DateTime.Now;
            _unitOfWork.PenaltyAppeals.Update(appeal);

            if (approve)
            {
                if (appeal.TargetType == "JOB")
                {
                    var job = _unitOfWork.Jobs.GetById(appeal.TargetId);
                    if (job != null && !job.IsDeleted)
                    {
                        job.Status = "PUBLISHED";
                        job.UpdatedAt = DateTime.Now;
                        _unitOfWork.Jobs.Update(job);
                    }
                }
                else if (appeal.TargetType == "COMPANY")
                {
                    var company = _unitOfWork.Companies.GetById(appeal.TargetId);
                    if (company != null && !company.IsDeleted)
                    {
                        company.Status = "APPROVED";
                        company.UpdatedAt = DateTime.Now;
                        _unitOfWork.Companies.Update(company);
                    }
                    // Deactivate auto-created blacklist items from this company
                    foreach (var bl in _unitOfWork.EntityBlacklists.GetAll().Where(b => b.SourceCompanyId == appeal.CompanyId && b.IsActive).ToList())
                    {
                        bl.IsActive = false;
                        _unitOfWork.EntityBlacklists.Update(bl);
                    }
                }
            }

            // Notify employer members
            foreach (var m in _unitOfWork.CompanyMembers.GetAll().Where(m => m.CompanyId == appeal.CompanyId).ToList())
            {
                _unitOfWork.Notifications.Add(new Notification
                {
                    UserId = m.UserId,
                    Title = approve ? "Kháng cáo được chấp nhận - Đã khôi phục!" : "Kết quả xem xét kháng cáo",
                    Content = $"Đơn kháng cáo cho {(appeal.TargetType == "COMPANY" ? "Doanh nghiệp" : $"Tin #{appeal.TargetId}")} đã được {(approve ? "CHẤP NHẬN" : "TỪ CHỐI")}. Phản hồi từ Admin: {note}",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                });
            }

            _unitOfWork.Complete();
            return Task.FromResult((true, approve ? "Đã chấp nhận kháng cáo và khôi phục đối tượng." : "Đã từ chối đơn kháng cáo."));
        }
    }
}
