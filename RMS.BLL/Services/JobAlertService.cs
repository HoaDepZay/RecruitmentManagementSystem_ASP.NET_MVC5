using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    /// <summary>
    /// Service quản lý Job Alerts (Thông báo việc làm tự động).
    /// Xử lý nghiệp vụ UC-C05.
    /// </summary>
    public class JobAlertService : IJobAlertService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IRealtimeNotifier _realtimeNotifier;

        // Giới hạn tối đa alerts đang active / ứng viên (BR-C01)
        private const int MaxActiveAlerts = 5;

        public JobAlertService(
            IUnitOfWork unitOfWork,
            IEmailService emailService = null,
            IRealtimeNotifier realtimeNotifier = null)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _realtimeNotifier = realtimeNotifier;
        }

        /// <inheritdoc/>
        public async Task<List<JobAlertDto>> GetAlertsForCandidateAsync(int candidateId)
        {
            var alerts = _unitOfWork.CandidateJobAlerts.GetAll()
                .Where(a => a.CandidateId == candidateId)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            var result = new List<JobAlertDto>();
            foreach (var a in alerts)
            {
                string categoryName = null;
                if (a.CategoryId.HasValue)
                {
                    var cat = _unitOfWork.Categories.GetById(a.CategoryId.Value);
                    categoryName = cat?.Name;
                }

                string subCategoryName = null;
                if (a.SubCategoryId.HasValue)
                {
                    var sub = _unitOfWork.SubCategories.GetById(a.SubCategoryId.Value);
                    subCategoryName = sub?.Name;
                }

                string locationName = null;
                if (a.LocationId.HasValue)
                {
                    var loc = _unitOfWork.Locations.GetById(a.LocationId.Value);
                    locationName = loc?.Name;
                }

                result.Add(new JobAlertDto
                {
                    Id = a.Id,
                    CandidateId = a.CandidateId,
                    AlertName = a.AlertName,
                    Keywords = a.Keywords,
                    CategoryId = a.CategoryId,
                    CategoryName = categoryName,
                    SubCategoryId = a.SubCategoryId,
                    SubCategoryName = subCategoryName,
                    LocationId = a.LocationId,
                    LocationName = locationName,
                    SalaryMin = a.SalaryMin,
                    SalaryMax = a.SalaryMax,
                    JobType = a.JobType,
                    IsActive = a.IsActive,
                    CreatedAt = a.CreatedAt
                });
            }

            return result;
        }

        public Task<List<JobDetailDto>> GetMatchingJobsForAlertAsync(int alertId, int candidateId)
        {
            var alert = _unitOfWork.CandidateJobAlerts.GetById(alertId);
            if (alert == null || alert.CandidateId != candidateId)
            {
                return Task.FromResult(new List<JobDetailDto>());
            }

            var jobs = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted && j.Status == "PUBLISHED" && j.Deadline >= DateTime.Today)
                .ToList();
            var jobIds = jobs.Select(j => j.Id).ToList();
            var jobCategories = _unitOfWork.JobCategories.GetAll()
                .Where(jc => jobIds.Contains(jc.JobId)).ToList();
            var jobSubCategories = _unitOfWork.JobSubCategories.GetAll()
                .Where(jsc => jobIds.Contains(jsc.JobId)).ToList();
            var jobLocations = _unitOfWork.JobLocations.GetAll()
                .Where(jl => jobIds.Contains(jl.JobId)).ToList();
            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id);
            var categories = _unitOfWork.Categories.GetAll().ToDictionary(c => c.Id, c => c.Name);
            var locations = _unitOfWork.Locations.GetAll().ToDictionary(l => l.Id, l => l.Name);
            var levels = _unitOfWork.Levels.GetAll().ToDictionary(l => l.Id, l => l.Name);

            var matches = jobs
                .Where(job => MatchesAlert(
                    job,
                    alert,
                    jobCategories.Where(jc => jc.JobId == job.Id).Select(jc => jc.CategoryId).ToList(),
                    jobLocations.Where(jl => jl.JobId == job.Id).Select(jl => jl.LocationId).ToList(),
                    jobSubCategories.Where(jsc => jsc.JobId == job.Id).Select(jsc => jsc.SubCategoryId).ToList()))
                .OrderByDescending(job => job.CreatedAt)
                .Select(job =>
                {
                    companies.TryGetValue(job.CompanyId, out var company);
                    var categoryNames = jobCategories
                        .Where(jc => jc.JobId == job.Id && categories.ContainsKey(jc.CategoryId))
                        .Select(jc => categories[jc.CategoryId])
                        .ToList();
                    var locationNames = jobLocations
                        .Where(jl => jl.JobId == job.Id && locations.ContainsKey(jl.LocationId))
                        .Select(jl => locations[jl.LocationId])
                        .ToList();

                    return new JobDetailDto
                    {
                        Id = job.Id,
                        CompanyId = job.CompanyId,
                        CompanyName = company?.CompanyName ?? "Doanh nghiệp",
                        CompanyLogoUrl = company?.LogoUrl ?? "/images/default-company.png",
                        CompanyAddress = company?.Address,
                        Title = job.Title,
                        LevelId = job.LevelId,
                        LevelName = job.LevelId.HasValue && levels.ContainsKey(job.LevelId.Value)
                            ? levels[job.LevelId.Value]
                            : "Mọi cấp bậc",
                        JobType = job.JobType,
                        Quantity = job.Quantity,
                        Deadline = job.Deadline,
                        SalaryMin = job.SalaryMin,
                        SalaryMax = job.SalaryMax,
                        IsSalaryAgreement = job.IsSalaryAgreement,
                        JobDescription = job.JobDescription,
                        Benefits = job.Benefits,
                        Status = job.Status,
                        EducationLevel = job.EducationLevel,
                        ExperienceRequired = job.ExperienceRequired,
                        WorkProvince = job.WorkProvince,
                        WorkWard = job.WorkWard,
                        CreatedAt = job.CreatedAt,
                        Categories = categoryNames,
                        Locations = !string.IsNullOrWhiteSpace(job.WorkProvince)
                            ? new List<string> { string.IsNullOrWhiteSpace(job.WorkWard) ? job.WorkProvince : $"{job.WorkWard}, {job.WorkProvince}" }
                            : locationNames
                    };
                })
                .ToList();

            return Task.FromResult(matches);
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> CreateAlertAsync(int candidateId, CreateJobAlertDto dto)
        {
            // Kiểm tra ứng viên tồn tại
            var candidate = _unitOfWork.Candidates.GetById(candidateId);
            if (candidate == null || candidate.IsDeleted)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ ứng viên." };
            }

            // BR-C01: Tối đa 5 alerts đang active
            var activeCount = _unitOfWork.CandidateJobAlerts.GetAll()
                .Count(a => a.CandidateId == candidateId && a.IsActive);

            if (activeCount >= MaxActiveAlerts)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = $"Bạn đã đạt giới hạn tối đa {MaxActiveAlerts} job alerts đang hoạt động. Vui lòng tắt hoặc xóa alert cũ trước khi tạo mới."
                };
            }

            // BR-C03: Ít nhất 1 tiêu chí lọc phải được điền
            bool hasAtLeastOneCriteria =
                !string.IsNullOrWhiteSpace(dto.Keywords) ||
                dto.CategoryId.HasValue ||
                dto.SubCategoryId.HasValue ||
                dto.LocationId.HasValue ||
                dto.SalaryMin.HasValue ||
                dto.SalaryMax.HasValue ||
                !string.IsNullOrWhiteSpace(dto.JobType);

            if (!hasAtLeastOneCriteria)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Vui lòng điền ít nhất 1 tiêu chí lọc (từ khóa, ngành, địa điểm, mức lương hoặc loại hình công việc)."
                };
            }

            // Validate JobType nếu có
            var validJobTypes = new[] { "FULL_TIME", "PART_TIME", "REMOTE" };
            if (!string.IsNullOrWhiteSpace(dto.JobType) && !validJobTypes.Contains(dto.JobType.ToUpper()))
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Loại hình công việc không hợp lệ. Chọn: FULL_TIME, PART_TIME, hoặc REMOTE."
                };
            }

            var alert = new CandidateJobAlert
            {
                CandidateId = candidateId,
                AlertName = dto.AlertName.Trim(),
                Keywords = dto.Keywords?.Trim(),
                CategoryId = dto.CategoryId,
                SubCategoryId = dto.SubCategoryId,
                LocationId = dto.LocationId,
                SalaryMin = dto.SalaryMin,
                SalaryMax = dto.SalaryMax,
                JobType = string.IsNullOrWhiteSpace(dto.JobType) ? null : dto.JobType.ToUpper().Trim(),
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _unitOfWork.CandidateJobAlerts.Add(alert);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Tạo job alert thành công.", Data = alert.Id };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> ToggleAlertAsync(int alertId, int candidateId)
        {
            var alert = _unitOfWork.CandidateJobAlerts.GetById(alertId);
            if (alert == null || alert.CandidateId != candidateId)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy job alert." };
            }

            // Nếu muốn bật lại, kiểm tra giới hạn 5 alerts
            if (!alert.IsActive)
            {
                var activeCount = _unitOfWork.CandidateJobAlerts.GetAll()
                    .Count(a => a.CandidateId == candidateId && a.IsActive);

                if (activeCount >= MaxActiveAlerts)
                {
                    return new ServiceResultDto
                    {
                        Success = false,
                        Message = $"Bạn đã đạt giới hạn tối đa {MaxActiveAlerts} job alerts đang hoạt động."
                    };
                }
            }

            alert.IsActive = !alert.IsActive;
            _unitOfWork.CandidateJobAlerts.Update(alert);
            _unitOfWork.Complete();

            var statusText = alert.IsActive ? "bật" : "tắt";
            return new ServiceResultDto
            {
                Success = true,
                Message = $"Đã {statusText} job alert \"{alert.AlertName}\".",
                Data = alert.IsActive
            };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> DeleteAlertAsync(int alertId, int candidateId)
        {
            var alert = _unitOfWork.CandidateJobAlerts.GetById(alertId);
            if (alert == null || alert.CandidateId != candidateId)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy job alert." };
            }

            _unitOfWork.CandidateJobAlerts.Remove(alert);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Đã xóa job alert thành công." };
        }

        /// <inheritdoc/>
        public async Task ProcessJobAlertsAsync(int jobId)
        {
            // Lấy thông tin job mới
            var job = _unitOfWork.Jobs.GetById(jobId);
            if (job == null || job.IsDeleted || job.Status != "PUBLISHED") return;

            // Lấy categories và locations của job
            var jobCategoryIds = _unitOfWork.JobCategories.GetAll()
                .Where(jc => jc.JobId == jobId)
                .Select(jc => jc.CategoryId)
                .ToList();

            var jobSubCategoryIds = _unitOfWork.JobSubCategories.GetAll()
                .Where(jsc => jsc.JobId == jobId)
                .Select(jsc => jsc.SubCategoryId)
                .ToList();

            var jobLocationIds = _unitOfWork.JobLocations.GetAll()
                .Where(jl => jl.JobId == jobId)
                .Select(jl => jl.LocationId)
                .ToList();

            // Lấy tất cả alerts đang active
            var activeAlerts = _unitOfWork.CandidateJobAlerts.GetAll()
                .Where(a => a.IsActive)
                .ToList();

            var createdNotifications = new List<(int UserId, Notification Notif)>();

            foreach (var alert in activeAlerts)
            {
                if (!MatchesAlert(job, alert, jobCategoryIds, jobLocationIds, jobSubCategoryIds)) continue;

                // Lấy UserId của ứng viên để gửi notification
                var candidate = _unitOfWork.Candidates.GetById(alert.CandidateId);
                if (candidate == null || candidate.IsDeleted) continue;

                // Tạo in-app notification
                var company = _unitOfWork.Companies.GetById(job.CompanyId);
                var notification = new Notification
                {
                    UserId = candidate.UserId,
                    Title = $"Có việc làm mới phù hợp với alert \"{alert.AlertName}\"",
                    Content = $"Vị trí \"{job.Title}\" tại {company?.CompanyName} vừa được đăng và khớp với tiêu chí tìm kiếm của bạn.",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };

                _unitOfWork.Notifications.Add(notification);
                createdNotifications.Add((candidate.UserId, notification));
            }

            _unitOfWork.Complete();

            if (_realtimeNotifier != null)
            {
                foreach (var item in createdNotifications)
                {
                    try
                    {
                        await _realtimeNotifier.NotifyUserAsync(item.UserId, new
                        {
                            id = item.Notif.Id,
                            title = item.Notif.Title,
                            content = item.Notif.Content,
                            isRead = false,
                            linkUrl = $"/Job/Detail/{job.Id}",
                            timeAgo = "Vừa xong",
                            createdAt = item.Notif.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                        });
                    }
                    catch
                    {
                        // Bỏ qua nếu SignalR chưa có client kết nối
                    }
                }
            }
        }

        /// <inheritdoc/>
        public async Task<int> SendDailyJobAlertEmailsAsync(TimeSpan lookbackWindow, string baseUrl = "https://localhost:50992")
        {
            if (_emailService == null) return 0;

            var cutoff = DateTime.Now.Subtract(lookbackWindow);
            var newJobs = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted
                            && j.Status == "PUBLISHED"
                            && j.Deadline >= DateTime.Today
                            && j.CreatedAt >= cutoff)
                .OrderByDescending(j => j.CreatedAt)
                .ToList();

            if (!newJobs.Any()) return 0;

            var activeAlerts = _unitOfWork.CandidateJobAlerts.GetAll()
                .Where(a => a.IsActive)
                .ToList();

            if (!activeAlerts.Any()) return 0;

            var newJobIds = newJobs.Select(j => j.Id).ToHashSet();
            var allJobCategories = _unitOfWork.JobCategories.GetAll()
                .Where(jc => newJobIds.Contains(jc.JobId))
                .GroupBy(jc => jc.JobId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.CategoryId).ToList());

            var allJobSubCategories = _unitOfWork.JobSubCategories.GetAll()
                .Where(jsc => newJobIds.Contains(jsc.JobId))
                .GroupBy(jsc => jsc.JobId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.SubCategoryId).ToList());

            var allJobLocations = _unitOfWork.JobLocations.GetAll()
                .Where(jl => newJobIds.Contains(jl.JobId))
                .GroupBy(jl => jl.JobId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.LocationId).ToList());

            var companiesById = _unitOfWork.Companies.GetAll()
                .ToDictionary(c => c.Id, c => c.CompanyName);

            // Gom các tin mới khớp theo từng ứng viên (tránh gửi trùng tin hoặc spam nhiều email/ngày)
            var matchedByCandidate = new Dictionary<int, List<(Job Job, string AlertName)>>();

            foreach (var alert in activeAlerts)
            {
                foreach (var job in newJobs)
                {
                    var catIds = allJobCategories.ContainsKey(job.Id) ? allJobCategories[job.Id] : new List<int>();
                    var subCatIds = allJobSubCategories.ContainsKey(job.Id) ? allJobSubCategories[job.Id] : new List<int>();
                    var locIds = allJobLocations.ContainsKey(job.Id) ? allJobLocations[job.Id] : new List<int>();

                    if (!MatchesAlert(job, alert, catIds, locIds, subCatIds)) continue;

                    if (!matchedByCandidate.ContainsKey(alert.CandidateId))
                    {
                        matchedByCandidate[alert.CandidateId] = new List<(Job, string)>();
                    }

                    if (!matchedByCandidate[alert.CandidateId].Any(x => x.Job.Id == job.Id))
                    {
                        matchedByCandidate[alert.CandidateId].Add((job, alert.AlertName));
                    }
                }
            }

            if (!matchedByCandidate.Any()) return 0;

            var normalizedBaseUrl = (baseUrl ?? "https://localhost:50992").TrimEnd('/');
            int sentCount = 0;

            foreach (var kvp in matchedByCandidate)
            {
                var candidate = _unitOfWork.Candidates.GetById(kvp.Key);
                if (candidate == null || candidate.IsDeleted) continue;

                var user = _unitOfWork.Users.GetById(candidate.UserId);
                if (user == null || user.IsDeleted || !string.Equals(user.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(user.Email))
                    continue;

                var matchedJobs = kvp.Value;
                var sb = new StringBuilder();
                sb.Append($@"
                    <div style='font-family:Arial,sans-serif;max-width:620px;margin:0 auto;border:1px solid #e2e8f0;border-radius:16px;overflow:hidden;'>
                        <div style='background:linear-gradient(135deg,#063320,#00b14f);padding:24px;color:#ffffff;'>
                            <h2 style='margin:0;font-size:20px;'>NexusTalent Job Alert</h2>
                            <p style='margin:6px 0 0;font-size:13px;color:#d1fae5;'>Có <b>{matchedJobs.Count} việc làm mới</b> vừa đăng phù hợp với tiêu chí của bạn</p>
                        </div>
                        <div style='padding:20px;background:#ffffff;'>
                            <p style='margin-top:0;color:#334155;font-size:14px;'>Xin chào <b>{candidate.FullName}</b>,</p>
                            <p style='color:#475569;font-size:13px;'>Dưới đây là các cơ hội việc làm mới nhất trong 24 giờ qua khớp với Job Alert của bạn:</p>
                            <div style='margin:16px 0;'>");

                foreach (var item in matchedJobs.Take(10))
                {
                    var compName = companiesById.ContainsKey(item.Job.CompanyId) ? companiesById[item.Job.CompanyId] : "Doanh nghiệp";
                    var salaryText = item.Job.IsSalaryAgreement
                        ? "Thỏa thuận"
                        : $"{(item.Job.SalaryMin ?? 0):N0} - {(item.Job.SalaryMax ?? 0):N0} VNĐ";
                    var jobUrl = $"{normalizedBaseUrl}/Job/Detail/{item.Job.Id}";

                    sb.Append($@"
                                <div style='border:1px solid #e2e8f0;border-radius:12px;padding:14px;margin-bottom:10px;'>
                                    <div style='font-size:11px;color:#009643;font-weight:bold;margin-bottom:4px;'>Alert: {item.AlertName}</div>
                                    <a href='{jobUrl}' style='font-size:15px;font-weight:bold;color:#0f172a;text-decoration:none;'>{item.Job.Title}</a>
                                    <div style='font-size:13px;color:#475569;margin-top:4px;'>{compName} • Lương: <b>{salaryText}</b></div>
                                    <div style='font-size:12px;color:#64748b;margin-top:4px;'>Hạn nộp: {item.Job.Deadline:dd/MM/yyyy}</div>
                                </div>");
                }

                sb.Append($@"
                            </div>
                            <div style='text-align:center;margin-top:20px;'>
                                <a href='{normalizedBaseUrl}/JobAlert' style='display:inline-block;background:#00b14f;color:#ffffff;padding:10px 22px;border-radius:10px;text-decoration:none;font-weight:bold;font-size:13px;'>Quản lý Job Alert của bạn</a>
                            </div>
                            <p style='color:#94a3b8;font-size:12px;border-top:1px solid #f1f5f9;padding-top:14px;margin-top:22px;'>Trân trọng,<br>Đội ngũ NexusTalent</p>
                        </div>
                    </div>");

                try
                {
                    await _emailService.SendEmailAsync(
                        user.Email,
                        $"[NexusTalent] {matchedJobs.Count} việc làm mới phù hợp với Job Alert của bạn",
                        sb.ToString());
                    sentCount++;
                }
                catch
                {
                    // Tiếp tục gửi các ứng viên khác nếu 1 địa chỉ email lỗi
                }
            }

            return sentCount;
        }

        /// <summary>Kiểm tra xem job có khớp với tiêu chí của alert không (AND logic)</summary>
        private bool MatchesAlert(
            Job job,
            CandidateJobAlert alert,
            List<int> jobCategoryIds,
            List<int> jobLocationIds,
            List<int> jobSubCategoryIds = null)
        {
            // Match Keywords (tách theo dấu phẩy/chấm phẩy, chỉ cần khớp 1 từ khóa trong Title hoặc JobDescription)
            if (!string.IsNullOrWhiteSpace(alert.Keywords))
            {
                var tokens = alert.Keywords
                    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(t => t.Trim())
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .Select(t => t.ToLowerInvariant())
                    .ToList();

                var titleLower = (job.Title ?? string.Empty).ToLowerInvariant();
                var descLower = (job.JobDescription ?? string.Empty).ToLowerInvariant();

                bool keywordMatch = tokens.Any(kw => titleLower.Contains(kw) || descLower.Contains(kw));
                if (!keywordMatch) return false;
            }

            // Match Category
            if (alert.CategoryId.HasValue)
            {
                if (!jobCategoryIds.Contains(alert.CategoryId.Value)) return false;
            }

            // Match SubCategory
            if (alert.SubCategoryId.HasValue)
            {
                if (jobSubCategoryIds == null || !jobSubCategoryIds.Contains(alert.SubCategoryId.Value)) return false;
            }

            // Match Location
            if (alert.LocationId.HasValue)
            {
                if (!jobLocationIds.Contains(alert.LocationId.Value)) return false;
            }

            // Match JobType
            if (!string.IsNullOrWhiteSpace(alert.JobType))
            {
                if (job.JobType == null || !job.JobType.Equals(alert.JobType, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            // Match Salary (khoảng lương của job phải giao với khoảng alert)
            if (alert.SalaryMin.HasValue || alert.SalaryMax.HasValue)
            {
                // Nếu job thỏa thuận lương thì không match salary range
                if (job.IsSalaryAgreement) return false;

                var jobMin = job.SalaryMin ?? 0;
                var jobMax = job.SalaryMax ?? decimal.MaxValue;
                var alertMin = alert.SalaryMin ?? 0;
                var alertMax = alert.SalaryMax ?? decimal.MaxValue;

                // Không giao nhau nếu: jobMax < alertMin hoặc jobMin > alertMax
                if (jobMax < alertMin || jobMin > alertMax) return false;
            }

            return true;
        }
    }
}
