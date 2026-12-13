using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class JobService : IJobService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJobAlertService _jobAlertService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;

        public JobService(
            IUnitOfWork unitOfWork,
            IJobAlertService jobAlertService = null,
            IEmailService emailService = null,
            INotificationService notificationService = null)
        {
            _unitOfWork = unitOfWork;
            _jobAlertService = jobAlertService;
            _emailService = emailService;
            _notificationService = notificationService;
        }

        public async Task<List<EmployerJobItemDto>> GetEmployerJobsAsync(int companyId, string statusFilter = null)
        {
            var jobs = _unitOfWork.Jobs.GetAll()
                .Where(j => j.CompanyId == companyId && !j.IsDeleted)
                .ToList();

            var jobIds = jobs.Select(j => j.Id).ToList();

            // Load levels
            var levels = _unitOfWork.Levels.GetAll().ToDictionary(l => l.Id, l => l.Name);

            // Load Job Categories
            var jobCategories = _unitOfWork.JobCategories.GetAll()
                .Where(jc => jobIds.Contains(jc.JobId))
                .ToList();
            var allCategories = _unitOfWork.Categories.GetAll().ToDictionary(c => c.Id, c => c.Name);

            // Load Job Locations
            var jobLocations = _unitOfWork.JobLocations.GetAll()
                .Where(jl => jobIds.Contains(jl.JobId))
                .ToList();
            var allLocations = _unitOfWork.Locations.GetAll().ToDictionary(l => l.Id, l => l.Name);

            // Load applications count for metrics
            var applications = _unitOfWork.Applications.GetAll()
                .Where(a => jobIds.Contains(a.JobId) && !a.IsDeleted)
                .ToList();

            var result = new List<EmployerJobItemDto>();

            foreach (var j in jobs)
            {
                var jCategories = jobCategories
                    .Where(jc => jc.JobId == j.Id && allCategories.ContainsKey(jc.CategoryId))
                    .Select(jc => allCategories[jc.CategoryId])
                    .ToList();

                var jLocations = jobLocations
                    .Where(jl => jl.JobId == j.Id && allLocations.ContainsKey(jl.LocationId))
                    .Select(jl => allLocations[jl.LocationId])
                    .ToList();

                var jApps = applications.Where(a => a.JobId == j.Id).ToList();

                // Auto expire check (UC-E06: filter after computing effectiveStatus so EXPIRED/PUBLISHED tabs are accurate)
                var effectiveStatus = j.Status;
                if (j.Status == "PUBLISHED" && j.Deadline.Date < DateTime.Today)
                {
                    effectiveStatus = "EXPIRED";
                }

                if (!string.IsNullOrEmpty(statusFilter) &&
                    !effectiveStatus.Equals(statusFilter, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                result.Add(new EmployerJobItemDto
                {
                    Id = j.Id,
                    Title = j.Title,
                    LevelName = j.LevelId.HasValue && levels.ContainsKey(j.LevelId.Value) ? levels[j.LevelId.Value] : "Tất cả cấp bậc",
                    JobType = j.JobType,
                    Deadline = j.Deadline,
                    Status = effectiveStatus,
                    CreatedAt = j.CreatedAt,
                    SalaryMin = j.SalaryMin,
                    SalaryMax = j.SalaryMax,
                    IsSalaryAgreement = j.IsSalaryAgreement,
                    TotalApplicants = jApps.Count,
                    PendingCount = jApps.Count(a => a.Status == "PENDING"),
                    ViewedCount = jApps.Count(a => a.Status == "VIEWED"),
                    InterviewCount = jApps.Count(a => a.Status == "INTERVIEW"),
                    RejectedCount = jApps.Count(a => a.Status == "REJECTED"),
                    Categories = jCategories,
                    Locations = jLocations
                });
            }

            return result.OrderByDescending(j => j.CreatedAt).ToList();
        }

        public async Task<JobDetailDto> GetJobDetailForEditAsync(int jobId, int companyId)
        {
            var job = _unitOfWork.Jobs.GetById(jobId);
            if (job == null || job.IsDeleted || job.CompanyId != companyId)
            {
                return null;
            }

            var catIds = _unitOfWork.JobCategories.GetAll()
                .Where(jc => jc.JobId == job.Id)
                .Select(jc => jc.CategoryId)
                .ToList();

            var locIds = _unitOfWork.JobLocations.GetAll()
                .Where(jl => jl.JobId == job.Id)
                .Select(jl => jl.LocationId)
                .ToList();

            return new JobDetailDto
            {
                Id = job.Id,
                CompanyId = job.CompanyId,
                Title = job.Title,
                LevelId = job.LevelId,
                JobType = job.JobType,
                Quantity = job.Quantity,
                Deadline = job.Deadline,
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                IsSalaryAgreement = job.IsSalaryAgreement,
                JobDescription = job.JobDescription,
                Requirements = job.Requirements,
                Benefits = job.Benefits,
                Status = job.Status,
                EducationLevel = job.EducationLevel,
                ExperienceRequired = job.ExperienceRequired,
                WorkProvince = job.WorkProvince,
                WorkWard = job.WorkWard,
                CategoryIds = catIds,
                SubCategoryIds = _unitOfWork.JobSubCategories.GetAll().Where(jsc => jsc.JobId == job.Id).Select(jsc => jsc.SubCategoryId).ToList(),
                LocationIds = locIds,
                CreatedAt = job.CreatedAt
            };
        }

        public async Task<ServiceResultDto> CreateJobAsync(CreateJobDto dto, int companyId, int userId)
        {
            var role = GetMemberRole(companyId, userId);
            if (string.IsNullOrEmpty(role))
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Tài khoản của bạn chưa được liên kết với công ty này."
                };
            }

            // RBAC: Chỉ ADMIN và HR_MANAGER có quyền đăng tin tuyển dụng
            if (role != "ADMIN" && role != "HR_MANAGER")
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Chỉ Quản trị viên (ADMIN) hoặc Trưởng nhóm HR (HR_MANAGER) mới có quyền đăng tin tuyển dụng."
                };
            }

            // BR-E01: Công ty phải ở trạng thái APPROVED mới được đăng tin
            var company = _unitOfWork.Companies.GetById(companyId);
            if (company == null || company.IsDeleted)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Không tìm thấy hồ sơ công ty."
                };
            }

            if (company.Status != "APPROVED")
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Công ty của bạn chưa được Admin phê duyệt (APPROVED), chưa thể đăng tin tuyển dụng."
                };
            }

            if (dto.Deadline.Date < DateTime.Today)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Hạn nộp hồ sơ phải từ ngày hôm nay trở đi."
                };
            }

            if (!dto.IsSalaryAgreement)
            {
                if (dto.SalaryMin.HasValue && dto.SalaryMax.HasValue && dto.SalaryMin > dto.SalaryMax)
                {
                    return new ServiceResultDto
                    {
                        Success = false,
                        Message = "Mức lương tối thiểu không được lớn hơn mức lương tối đa."
                    };
                }
            }

            var job = new Job
            {
                CompanyId = companyId,
                Title = dto.Title.Trim(),
                LevelId = dto.LevelId,
                JobType = dto.JobType,
                Quantity = dto.Quantity > 0 ? dto.Quantity : 1,
                Deadline = dto.Deadline.Date,
                SalaryMin = dto.IsSalaryAgreement ? null : dto.SalaryMin,
                SalaryMax = dto.IsSalaryAgreement ? null : dto.SalaryMax,
                IsSalaryAgreement = dto.IsSalaryAgreement,
                JobDescription = dto.JobDescription,
                Requirements = dto.Requirements,
                Benefits = dto.Benefits,
                EducationLevel = dto.EducationLevel,
                ExperienceRequired = dto.ExperienceRequired,
                WorkProvince = dto.WorkProvince,
                WorkWard = dto.WorkWard,
                Status = "PUBLISHED",
                IsDeleted = false,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _unitOfWork.Jobs.Add(job);
            _unitOfWork.Complete();

            // Add categories (including custom category if provided)
            var catIdsToAdd = dto.CategoryIds != null ? dto.CategoryIds.Distinct().ToList() : new List<int>();
            if (!string.IsNullOrWhiteSpace(dto.CustomCategoryName))
            {
                var customCatId = EnsureCustomCategory(dto.CustomCategoryName);
                if (customCatId > 0 && !catIdsToAdd.Contains(customCatId))
                    catIdsToAdd.Add(customCatId);
            }
            foreach (var catId in catIdsToAdd)
            {
                _unitOfWork.JobCategories.Add(new JobCategory { JobId = job.Id, CategoryId = catId });
            }

            // Add sub-categories
            SyncJobSubCategories(job.Id, dto.SubCategoryIds);

            // Add locations (fallback to matching WorkProvince if LocationIds empty)
            var locIdsToAdd = ResolveLocationIds(dto.LocationIds, dto.WorkProvince);
            foreach (var locId in locIdsToAdd)
            {
                _unitOfWork.JobLocations.Add(new JobLocation { JobId = job.Id, LocationId = locId });
            }

            _unitOfWork.Complete();

            // Quét tin mới khớp Job Alert & thông báo cho ứng viên đang theo dõi công ty
            if (_jobAlertService != null)
            {
                try
                {
                    await _jobAlertService.ProcessJobAlertsAsync(job.Id);
                }
                catch { }
            }

            try
            {
                await NotifyCompanyFollowersAsync(job);
            }
            catch { }

            return new ServiceResultDto
            {
                Success = true,
                Message = "Đăng tin tuyển dụng thành công!",
                Data = job.Id
            };
        }

        public async Task<ServiceResultDto> UpdateJobAsync(UpdateJobDto dto, int companyId, int userId)
        {
            var role = GetMemberRole(companyId, userId);
            if (string.IsNullOrEmpty(role))
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Tài khoản của bạn chưa được liên kết với công ty này."
                };
            }

            if (role != "ADMIN" && role != "HR_MANAGER")
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Chỉ Quản trị viên (ADMIN) hoặc Trưởng nhóm HR (HR_MANAGER) mới có quyền chỉnh sửa tin tuyển dụng."
                };
            }

            var job = _unitOfWork.Jobs.GetById(dto.Id);
            if (job == null || job.IsDeleted || job.CompanyId != companyId)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy tin tuyển dụng." };
            }

            if (!dto.IsSalaryAgreement)
            {
                if (dto.SalaryMin.HasValue && dto.SalaryMax.HasValue && dto.SalaryMin > dto.SalaryMax)
                {
                    return new ServiceResultDto
                    {
                        Success = false,
                        Message = "Mức lương tối thiểu không được lớn hơn mức lương tối đa."
                    };
                }
            }

            job.Title = dto.Title.Trim();
            job.LevelId = dto.LevelId;
            job.JobType = dto.JobType;
            job.Quantity = dto.Quantity > 0 ? dto.Quantity : 1;
            job.Deadline = dto.Deadline.Date;
            job.SalaryMin = dto.IsSalaryAgreement ? null : dto.SalaryMin;
            job.SalaryMax = dto.IsSalaryAgreement ? null : dto.SalaryMax;
            job.IsSalaryAgreement = dto.IsSalaryAgreement;
            job.JobDescription = dto.JobDescription;
            job.Requirements = dto.Requirements;
            job.Benefits = dto.Benefits;
            job.EducationLevel = dto.EducationLevel;
            job.ExperienceRequired = dto.ExperienceRequired;
            job.WorkProvince = dto.WorkProvince;
            job.WorkWard = dto.WorkWard;
            job.UpdatedAt = DateTime.Now;

            // Update categories (including custom category if provided)
            var existingCats = _unitOfWork.JobCategories.GetAll().Where(jc => jc.JobId == job.Id).ToList();
            foreach (var c in existingCats) _unitOfWork.JobCategories.Remove(c);
            var catIdsToAdd = dto.CategoryIds != null ? dto.CategoryIds.Distinct().ToList() : new List<int>();
            if (!string.IsNullOrWhiteSpace(dto.CustomCategoryName))
            {
                var customCatId = EnsureCustomCategory(dto.CustomCategoryName);
                if (customCatId > 0 && !catIdsToAdd.Contains(customCatId))
                    catIdsToAdd.Add(customCatId);
            }
            foreach (var catId in catIdsToAdd)
            {
                _unitOfWork.JobCategories.Add(new JobCategory { JobId = job.Id, CategoryId = catId });
            }

            // Update sub-categories
            SyncJobSubCategories(job.Id, dto.SubCategoryIds);

            // Update locations
            var existingLocs = _unitOfWork.JobLocations.GetAll().Where(jl => jl.JobId == job.Id).ToList();
            foreach (var l in existingLocs) _unitOfWork.JobLocations.Remove(l);
            var locIdsToAdd = ResolveLocationIds(dto.LocationIds, dto.WorkProvince);
            foreach (var locId in locIdsToAdd)
            {
                _unitOfWork.JobLocations.Add(new JobLocation { JobId = job.Id, LocationId = locId });
            }

            _unitOfWork.Jobs.Update(job);
            _unitOfWork.Complete();

            return new ServiceResultDto
            {
                Success = true,
                Message = "Cập nhật tin tuyển dụng thành công!"
            };
        }

        private void SyncJobSubCategories(int jobId, List<int> subCategoryIds)
        {
            var existingSubs = _unitOfWork.JobSubCategories.GetAll().Where(jsc => jsc.JobId == jobId).ToList();
            foreach (var s in existingSubs) _unitOfWork.JobSubCategories.Remove(s);

            if (subCategoryIds == null) return;
            foreach (var subId in subCategoryIds.Distinct())
            {
                _unitOfWork.JobSubCategories.Add(new JobSubCategory { JobId = jobId, SubCategoryId = subId });
            }
        }

        public async Task<ServiceResultDto> ChangeJobStatusAsync(int jobId, string newStatus, int companyId, int userId)
        {
            var role = GetMemberRole(companyId, userId);
            if (string.IsNullOrEmpty(role))
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Tài khoản của bạn chưa được liên kết với công ty này."
                };
            }

            if (role != "ADMIN" && role != "HR_MANAGER")
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Chỉ Quản trị viên (ADMIN) hoặc Trưởng nhóm HR (HR_MANAGER) mới có quyền đóng/mở lại tin tuyển dụng."
                };
            }

            var job = _unitOfWork.Jobs.GetById(jobId);
            if (job == null || job.IsDeleted || job.CompanyId != companyId)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy tin tuyển dụng." };
            }

            var normalizedStatus = (newStatus ?? string.Empty).Trim().ToUpper();
            if (normalizedStatus != "PUBLISHED" && normalizedStatus != "CLOSED")
            {
                return new ServiceResultDto { Success = false, Message = "Trạng thái không hợp lệ." };
            }

            if (string.Equals(job.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase)
                || string.Equals(job.Status, "UNDER_REVIEW", StringComparison.OrdinalIgnoreCase))
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Tin tuyển dụng đang bị khóa hoặc tạm ẩn do vi phạm quy chế sàn, không thể tự mở lại."
                };
            }

            if (normalizedStatus == "PUBLISHED")
            {
                var company = _unitOfWork.Companies.GetById(companyId);
                if (company == null || company.IsDeleted || company.Status != "APPROVED")
                {
                    return new ServiceResultDto
                    {
                        Success = false,
                        Message = "Công ty chưa ở trạng thái được phê duyệt (APPROVED), không thể mở lại tin tuyển dụng."
                    };
                }
            }

            if (normalizedStatus == "PUBLISHED" && job.Deadline.Date < DateTime.Today)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Hạn nộp hồ sơ của tin tuyển dụng đã qua. Vui lòng gia hạn thêm ngày trước khi mở lại tin."
                };
            }

            var oldStatus = job.Status;
            job.Status = normalizedStatus;
            job.UpdatedAt = DateTime.Now;
            _unitOfWork.Jobs.Update(job);
            _unitOfWork.Complete();

            if (normalizedStatus == "PUBLISHED" && !string.Equals(oldStatus, "PUBLISHED", StringComparison.OrdinalIgnoreCase))
            {
                try { await NotifyCompanyFollowersAsync(job); } catch { }
            }

            var statusMsg = normalizedStatus == "PUBLISHED" ? "Mở lại tin tuyển dụng thành công!" : "Đã đóng tin tuyển dụng thành công.";
            return new ServiceResultDto { Success = true, Message = statusMsg };
        }

        private async Task NotifyCompanyFollowersAsync(Job job)
        {
            if (job == null || !string.Equals(job.Status, "PUBLISHED", StringComparison.OrdinalIgnoreCase)) return;

            var followers = _unitOfWork.CandidateFollowedCompanies.GetAll()
                .Where(f => f.CompanyId == job.CompanyId)
                .ToList();
            if (!followers.Any()) return;

            var company = _unitOfWork.Companies.GetById(job.CompanyId);
            var companyName = company?.CompanyName ?? "Doanh nghiệp bạn theo dõi";

            var candidateIds = followers.Select(f => f.CandidateId).Distinct().ToHashSet();
            var candidates = _unitOfWork.Candidates.GetAll()
                .Where(c => candidateIds.Contains(c.Id) && !c.IsDeleted)
                .ToList();
            var userIds = candidates.Select(c => c.UserId).Distinct().ToHashSet();
            var users = _unitOfWork.Users.GetAll()
                .Where(u => userIds.Contains(u.Id) && !u.IsDeleted)
                .ToDictionary(u => u.Id);

            var notifTitle = $"[{companyName}] vừa đăng tin tuyển dụng mới";
            var notifContent = $"Công ty {companyName} bạn đang theo dõi vừa đăng tuyển vị trí: {job.Title} (Hạn nộp: {job.Deadline:dd/MM/yyyy}).";
            var jobLink = $"/Job/Detail/{job.Id}";

            foreach (var cand in candidates)
            {
                if (!users.TryGetValue(cand.UserId, out var user)) continue;

                if (_notificationService != null)
                {
                    await _notificationService.CreateUserNotificationAsync(cand.UserId, notifTitle, notifContent, jobLink);
                }
                else
                {
                    _unitOfWork.Notifications.Add(new Notification
                    {
                        UserId = cand.UserId,
                        Title = notifTitle,
                        Content = notifContent,
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });
                }

                if (_emailService != null && !string.IsNullOrWhiteSpace(user.Email))
                {
                    try
                    {
                        var subject = $"[Theo dõi công ty] {companyName} vừa tuyển dụng: {job.Title}";
                        var body = $@"
                            <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:600px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                                <h2 style='color:#00b14f;'>THÔNG BÁO VIỆC LÀM TỪ CÔNG TY BẠN THEO DÕI</h2>
                                <p>Xin chào <b>{cand.FullName}</b>,</p>
                                <p>Doanh nghiệp <b>{companyName}</b> mà bạn đang theo dõi trên NexusTalent vừa đăng tin tuyển dụng mới:</p>
                                <div style='background:#f0fdf4;border-left:4px solid #00b14f;padding:14px 16px;margin:16px 0;border-radius:0 8px 8px 0;'>
                                    <p style='margin:4px 0;font-size:15px;'><b>{job.Title}</b></p>
                                    <p style='margin:4px 0;font-size:13px;color:#475569;'>Hạn nộp hồ sơ: {job.Deadline:dd/MM/yyyy}</p>
                                </div>
                                <p style='margin-top:18px;'>
                                    <a href='http://localhost:57791/Job/Detail/{job.Id}' style='background:#00b14f;color:#fff;padding:10px 20px;text-decoration:none;border-radius:8px;font-weight:bold;display:inline-block;'>Xem chi tiết &amp; Ứng tuyển ngay</a>
                                </p>
                            </div>";
                        await _emailService.SendEmailAsync(user.Email, subject, body);
                    }
                    catch { }
                }
            }

            if (_notificationService == null)
            {
                _unitOfWork.Complete();
            }
        }

        public async Task<ServiceResultDto> DeleteJobAsync(int jobId, int companyId, int userId)
        {
            var role = GetMemberRole(companyId, userId);
            if (role != "ADMIN")
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Chỉ Quản trị viên (ADMIN) mới có quyền xóa tin tuyển dụng."
                };
            }

            var job = _unitOfWork.Jobs.GetById(jobId);
            if (job == null || job.IsDeleted || job.CompanyId != companyId)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy tin tuyển dụng." };
            }

            job.IsDeleted = true;
            job.UpdatedAt = DateTime.Now;
            _unitOfWork.Jobs.Update(job);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Đã xóa tin tuyển dụng thành công." };
        }

        public async Task<List<JobDetailDto>> SearchPublicJobsAsync(JobFilterDto filter)
        {
            var jobs = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted && j.Status == "PUBLISHED" && j.Deadline >= DateTime.Today)
                .ToList();

            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id);
            var levels = _unitOfWork.Levels.GetAll().ToDictionary(l => l.Id, l => l.Name);

            var jobIds = jobs.Select(j => j.Id).ToList();
            var jobCategories = _unitOfWork.JobCategories.GetAll().Where(jc => jobIds.Contains(jc.JobId)).ToList();
            var allCategories = _unitOfWork.Categories.GetAll().ToDictionary(c => c.Id, c => c.Name);

            var jobLocations = _unitOfWork.JobLocations.GetAll().Where(jl => jobIds.Contains(jl.JobId)).ToList();
            var allLocations = _unitOfWork.Locations.GetAll().ToDictionary(l => l.Id, l => l.Name);

            // Filtering
            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.Trim().ToLower();
                jobs = jobs.Where(j =>
                    j.Title.ToLower().Contains(kw) ||
                    (companies.ContainsKey(j.CompanyId) && companies[j.CompanyId].CompanyName.ToLower().Contains(kw)) ||
                    j.JobDescription.ToLower().Contains(kw)
                ).ToList();
            }

            if (filter.CategoryId.HasValue)
            {
                var matchingJobIds = jobCategories
                    .Where(jc => jc.CategoryId == filter.CategoryId.Value)
                    .Select(jc => jc.JobId)
                    .ToHashSet();
                jobs = jobs.Where(j => matchingJobIds.Contains(j.Id)).ToList();
            }

            if (filter.SubCategoryId.HasValue || (filter.SubCategoryIds != null && filter.SubCategoryIds.Any()))
            {
                var targetSubIds = new HashSet<int>();
                if (filter.SubCategoryId.HasValue) targetSubIds.Add(filter.SubCategoryId.Value);
                if (filter.SubCategoryIds != null)
                {
                    foreach (var sid in filter.SubCategoryIds) targetSubIds.Add(sid);
                }
                var matchingSubJobIds = _unitOfWork.JobSubCategories.GetAll()
                    .Where(jsc => targetSubIds.Contains(jsc.SubCategoryId))
                    .Select(jsc => jsc.JobId)
                    .ToHashSet();
                jobs = jobs.Where(j => matchingSubJobIds.Contains(j.Id)).ToList();
            }

            if (filter.LocationId.HasValue)
            {
                var matchingJobIds = jobLocations
                    .Where(jl => jl.LocationId == filter.LocationId.Value)
                    .Select(jl => jl.JobId)
                    .ToHashSet();
                jobs = jobs.Where(j => matchingJobIds.Contains(j.Id)).ToList();
            }

            if (filter.LevelId.HasValue)
            {
                jobs = jobs.Where(j => j.LevelId == filter.LevelId.Value).ToList();
            }

            if (!string.IsNullOrWhiteSpace(filter.JobType))
            {
                jobs = jobs.Where(j => j.JobType.Equals(filter.JobType, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (filter.SalaryMin.HasValue && filter.SalaryMin.Value > 0)
            {
                jobs = jobs.Where(j => !j.IsSalaryAgreement && ((j.SalaryMax.HasValue && j.SalaryMax.Value >= filter.SalaryMin.Value) || (j.SalaryMin.HasValue && j.SalaryMin.Value >= filter.SalaryMin.Value))).ToList();
            }

            // Pagination with SEARCH_JOB_TOP priority ranking
            var now = DateTime.Now;
            var topSectionId = _unitOfWork.PlacementSections.GetAll()
                .Where(s => s.Code == "SEARCH_JOB_TOP" && s.IsActive)
                .Select(s => (int?)s.Id)
                .FirstOrDefault();

            var topPriorities = topSectionId.HasValue
                ? _unitOfWork.JobPlacements.GetAll()
                    .Where(p => p.SectionId == topSectionId.Value && p.IsActive && p.StartAt <= now && (!p.EndAt.HasValue || p.EndAt.Value >= now))
                    .GroupBy(p => p.JobId)
                    .ToDictionary(g => g.Key, g => g.Max(p => p.Priority))
                : new Dictionary<int, int>();

            filter.TotalCount = jobs.Count;
            if (filter.Page < 1) filter.Page = 1;

            IEnumerable<Job> ordered = (filter.SortBy ?? "priority").ToLowerInvariant() switch
            {
                "newest" => jobs.OrderByDescending(j => j.CreatedAt),
                "salary_desc" => jobs.OrderByDescending(j => j.IsSalaryAgreement ? -1m : (j.SalaryMax ?? j.SalaryMin ?? 0m)).ThenByDescending(j => j.CreatedAt),
                _ => jobs.OrderByDescending(j => topPriorities.ContainsKey(j.Id) ? 1 : 0)
                         .ThenByDescending(j => topPriorities.ContainsKey(j.Id) ? topPriorities[j.Id] : 0)
                         .ThenByDescending(j => j.CreatedAt)
            };

            var pagedJobs = ordered
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            var result = new List<JobDetailDto>();

            foreach (var j in pagedJobs)
            {
                companies.TryGetValue(j.CompanyId, out var comp);

                var jCats = jobCategories
                    .Where(jc => jc.JobId == j.Id && allCategories.ContainsKey(jc.CategoryId))
                    .Select(jc => allCategories[jc.CategoryId])
                    .ToList();

                var jLocs = jobLocations
                    .Where(jl => jl.JobId == j.Id && allLocations.ContainsKey(jl.LocationId))
                    .Select(jl => allLocations[jl.LocationId])
                    .ToList();

                result.Add(new JobDetailDto
                {
                    Id = j.Id,
                    CompanyId = j.CompanyId,
                    CompanyName = comp?.CompanyName ?? "Doanh nghiệp",
                    CompanyLogoUrl = comp?.LogoUrl ?? "/images/default-company.png",
                    CompanyAddress = comp?.Address,
                    Title = j.Title,
                    LevelId = j.LevelId,
                    LevelName = j.LevelId.HasValue && levels.ContainsKey(j.LevelId.Value) ? levels[j.LevelId.Value] : "Mọi cấp bậc",
                    JobType = j.JobType,
                    Quantity = j.Quantity,
                    Deadline = j.Deadline,
                    SalaryMin = j.SalaryMin,
                    SalaryMax = j.SalaryMax,
                    IsSalaryAgreement = j.IsSalaryAgreement,
                    JobDescription = j.JobDescription,
                    Requirements = j.Requirements,
                    Benefits = j.Benefits,
                    Status = j.Status,
                    CreatedAt = j.CreatedAt,
                    Categories = jCats,
                    Locations = !string.IsNullOrWhiteSpace(j.WorkProvince)
                        ? new List<string> { string.IsNullOrWhiteSpace(j.WorkWard) ? j.WorkProvince : $"{j.WorkWard}, {j.WorkProvince}" }
                        : jLocs
                });
            }

            return result;
        }

        public async Task<JobDetailDto> GetPublicJobDetailAsync(int jobId, int? candidateUserId = null)
        {
            var job = _unitOfWork.Jobs.GetById(jobId);
            if (job == null || job.IsDeleted
                || string.Equals(job.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase)
                || string.Equals(job.Status, "UNDER_REVIEW", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var company = _unitOfWork.Companies.GetById(job.CompanyId);
            if (company == null || company.IsDeleted || string.Equals(company.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            var levels = _unitOfWork.Levels.GetAll().ToDictionary(l => l.Id, l => l.Name);

            var catIds = _unitOfWork.JobCategories.GetAll().Where(jc => jc.JobId == job.Id).Select(jc => jc.CategoryId).ToList();
            var allCats = _unitOfWork.Categories.GetAll().ToDictionary(c => c.Id, c => c.Name);
            var categories = catIds.Where(id => allCats.ContainsKey(id)).Select(id => allCats[id]).ToList();

            var locIds = _unitOfWork.JobLocations.GetAll().Where(jl => jl.JobId == job.Id).Select(jl => jl.LocationId).ToList();
            var allLocs = _unitOfWork.Locations.GetAll().ToDictionary(l => l.Id, l => l.Name);
            var locations = locIds.Where(id => allLocs.ContainsKey(id)).Select(id => allLocs[id]).ToList();

            var totalApplicants = _unitOfWork.Applications.GetAll().Count(a => a.JobId == job.Id && !a.IsDeleted);

            bool isSaved = false;
            bool hasApplied = false;
            string applicationStatus = null;

            if (candidateUserId.HasValue)
            {
                var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(c => c.UserId == candidateUserId.Value && !c.IsDeleted);
                if (candidate != null)
                {
                    isSaved = _unitOfWork.SavedJobs.GetAll().Any(s => s.CandidateId == candidate.Id && s.JobId == job.Id);
                    var application = _unitOfWork.Applications.GetAll().FirstOrDefault(a => a.CandidateId == candidate.Id && a.JobId == job.Id && !a.IsDeleted);
                    if (application != null)
                    {
                        hasApplied = true;
                        applicationStatus = application.Status;
                    }
                }
            }

            return new JobDetailDto
            {
                Id = job.Id,
                CompanyId = job.CompanyId,
                CompanyName = company?.CompanyName ?? "Doanh nghiệp",
                CompanyLogoUrl = company?.LogoUrl ?? "/images/default-company.png",
                CompanyAddress = company?.Address,
                CompanyWebsite = company?.Website,
                CompanySize = company?.CompanySize,
                CompanyIndustry = company?.Industry,
                Title = job.Title,
                LevelId = job.LevelId,
                LevelName = job.LevelId.HasValue && levels.ContainsKey(job.LevelId.Value) ? levels[job.LevelId.Value] : "Mọi cấp bậc",
                JobType = job.JobType,
                Quantity = job.Quantity,
                Deadline = job.Deadline,
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                IsSalaryAgreement = job.IsSalaryAgreement,
                JobDescription = job.JobDescription,
                Requirements = job.Requirements,
                Benefits = job.Benefits,
                Status = job.Status,
                EducationLevel = job.EducationLevel,
                ExperienceRequired = job.ExperienceRequired,
                WorkProvince = job.WorkProvince,
                WorkWard = job.WorkWard,
                CreatedAt = job.CreatedAt,
                UpdatedAt = job.UpdatedAt,
                Categories = categories,
                CategoryIds = catIds,
                SubCategoryIds = _unitOfWork.JobSubCategories.GetAll().Where(jsc => jsc.JobId == job.Id).Select(jsc => jsc.SubCategoryId).ToList(),
                SubCategories = (from jsc in _unitOfWork.JobSubCategories.GetAll().Where(x => x.JobId == job.Id).ToList()
                                 let sub = _unitOfWork.SubCategories.GetById(jsc.SubCategoryId)
                                 where sub != null
                                 select sub.Name).ToList(),
                Locations = !string.IsNullOrWhiteSpace(job.WorkProvince)
                    ? new List<string> { string.IsNullOrWhiteSpace(job.WorkWard) ? job.WorkProvince : $"{job.WorkWard}, {job.WorkProvince}" }
                    : locations,
                LocationIds = locIds,
                TotalApplicants = totalApplicants,
                IsSaved = isSaved,
                HasApplied = hasApplied,
                ApplicationStatus = applicationStatus
            };
        }

        private int EnsureCustomCategory(string customCategoryName)
        {
            var cleanName = customCategoryName.Trim();
            var existing = _unitOfWork.Categories.GetAll()
                .FirstOrDefault(c => c.Name.Equals(cleanName, StringComparison.OrdinalIgnoreCase));
            if (existing != null) return existing.Id;

            var newCat = new Category { Name = cleanName };
            _unitOfWork.Categories.Add(newCat);
            _unitOfWork.Complete();
            return newCat.Id;
        }

        private List<int> ResolveLocationIds(List<int> locationIds, string workProvince)
        {
            var result = locationIds != null ? locationIds.Distinct().ToList() : new List<int>();
            if (!result.Any() && !string.IsNullOrWhiteSpace(workProvince))
            {
                var cleanProv = workProvince.Replace("Thành phố ", "").Replace("Tỉnh ", "").Trim().ToLower();
                var matched = _unitOfWork.Locations.GetAll()
                    .FirstOrDefault(l => l.Name.ToLower().Contains(cleanProv) || cleanProv.Contains(l.Name.ToLower()));
                if (matched != null) result.Add(matched.Id);
            }
            return result;
        }

        private string GetMemberRole(int companyId, int userId)
        {
            var membership = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == userId);
            return membership?.CompanyRole;
        }
    }
}
