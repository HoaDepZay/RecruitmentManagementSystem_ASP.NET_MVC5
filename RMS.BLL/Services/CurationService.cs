using System;
using System.Collections.Generic;
using System.Linq;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public interface ICurationService
    {
        List<PlacementSectionDto> GetAllSections();
        List<JobPlacementItemDto> GetJobPlacements(string sectionCode = null, string activeFilter = null);
        List<CompanyPlacementItemDto> GetCompanyPlacements(string sectionCode = null, string activeFilter = null);

        ServiceResult<int> AddOrUpdateJobPlacement(CreateJobPlacementDto dto, int adminUserId, string source = "ADMIN_MANUAL");
        ServiceResult<bool> UpdateJobPlacement(int id, CreateJobPlacementDto dto);
        ServiceResult<bool> UpdateJobPlacementPriority(int id, int priority, DateTime? endAt, string badgeText, string badgeColor, bool isActive);
        ServiceResult<bool> DeleteJobPlacement(int id);

        ServiceResult<int> AddOrUpdateCompanyPlacement(CreateCompanyPlacementDto dto, int adminUserId, string source = "ADMIN_MANUAL");
        ServiceResult<bool> UpdateCompanyPlacement(int id, CreateCompanyPlacementDto dto);
        ServiceResult<bool> UpdateCompanyPlacementPriority(int id, int priority, DateTime? endAt, string badgeText, bool isActive);
        ServiceResult<bool> DeleteCompanyPlacement(int id);

        /// <summary>Lấy danh sách JobId đang được ghim hợp lệ theo mã Section (ưu tiên theo Priority DESC).</summary>
        Dictionary<int, JobPlacementItemDto> GetEffectiveJobPlacementsBySection(string sectionCode);

        /// <summary>Lấy danh sách CompanyId đang được ghim hợp lệ theo mã Section (ưu tiên theo Priority DESC).</summary>
        Dictionary<int, CompanyPlacementItemDto> GetEffectiveCompanyPlacementsBySection(string sectionCode);

        void DeactivatePlacementsForJob(int jobId);
        void DeactivatePlacementsForCompany(int companyId);
        int ExpireOutdatedPlacements();
    }

    public class CurationService : ICurationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CurationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private static DateTime? NormalizeEndAt(DateTime? endAt)
        {
            if (!endAt.HasValue) return null;
            return endAt.Value.TimeOfDay == TimeSpan.Zero
                ? endAt.Value.Date.AddDays(1).AddSeconds(-1)
                : endAt.Value;
        }

        public List<PlacementSectionDto> GetAllSections()
        {
            var now = DateTime.Now;
            var sections = _unitOfWork.PlacementSections.GetAll().OrderBy(s => s.Id).ToList();
            var activeJobPlacements = _unitOfWork.JobPlacements.GetAll()
                .Where(p => p.IsActive && p.StartAt <= now && (!p.EndAt.HasValue || p.EndAt.Value >= now))
                .GroupBy(p => p.SectionId)
                .ToDictionary(g => g.Key, g => g.Count());
            var activeCompPlacements = _unitOfWork.CompanyPlacements.GetAll()
                .Where(p => p.IsActive && p.StartAt <= now && (!p.EndAt.HasValue || p.EndAt.Value >= now))
                .GroupBy(p => p.SectionId)
                .ToDictionary(g => g.Key, g => g.Count());

            return sections.Select(s => new PlacementSectionDto
            {
                Id = s.Id,
                Code = s.Code,
                Name = s.Name,
                TargetType = s.TargetType,
                MaxSlots = s.MaxSlots,
                IsActive = s.IsActive,
                ActiveCount = s.TargetType == "JOB"
                    ? (activeJobPlacements.ContainsKey(s.Id) ? activeJobPlacements[s.Id] : 0)
                    : (activeCompPlacements.ContainsKey(s.Id) ? activeCompPlacements[s.Id] : 0)
            }).ToList();
        }

        public List<JobPlacementItemDto> GetJobPlacements(string sectionCode = null, string activeFilter = null)
        {
            var now = DateTime.Now;
            var sections = _unitOfWork.PlacementSections.GetAll().ToDictionary(s => s.Id, s => s);
            var jobs = _unitOfWork.Jobs.GetAll().ToDictionary(j => j.Id, j => j);
            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id, c => c);

            var query = _unitOfWork.JobPlacements.GetAll().ToList()
                .Select(p =>
                {
                    sections.TryGetValue(p.SectionId, out var sec);
                    jobs.TryGetValue(p.JobId, out var job);
                    Company comp = (job != null && companies.ContainsKey(job.CompanyId)) ? companies[job.CompanyId] : null;
                    bool effective = p.IsActive
                        && p.StartAt <= now
                        && (!p.EndAt.HasValue || p.EndAt.Value >= now)
                        && job != null && !job.IsDeleted && job.Status == "PUBLISHED" && job.Deadline >= DateTime.Today
                        && comp != null && !comp.IsDeleted && comp.Status == "APPROVED";

                    return new JobPlacementItemDto
                    {
                        Id = p.Id,
                        JobId = p.JobId,
                        JobTitle = job?.Title ?? $"Job #{p.JobId}",
                        JobStatus = job?.Status ?? "N/A",
                        CompanyId = comp?.Id ?? 0,
                        CompanyName = comp?.CompanyName ?? "N/A",
                        SectionId = p.SectionId,
                        SectionCode = sec?.Code ?? "",
                        SectionName = sec?.Name ?? "",
                        Priority = p.Priority,
                        BadgeText = p.BadgeText,
                        BadgeColor = p.BadgeColor ?? "emerald",
                        Source = p.Source,
                        StartAt = p.StartAt,
                        EndAt = p.EndAt,
                        IsActive = p.IsActive,
                        IsCurrentlyEffective = effective,
                        CreatedAt = p.CreatedAt
                    };
                });

            if (!string.IsNullOrWhiteSpace(sectionCode))
            {
                query = query.Where(x => string.Equals(x.SectionCode, sectionCode, StringComparison.OrdinalIgnoreCase));
            }

            if (activeFilter == "ACTIVE")
                query = query.Where(x => x.IsCurrentlyEffective);
            else if (activeFilter == "EXPIRED")
                query = query.Where(x => !x.IsActive || (x.EndAt.HasValue && x.EndAt.Value < now));

            return query.OrderByDescending(x => x.IsCurrentlyEffective)
                .ThenByDescending(x => x.Priority)
                .ThenByDescending(x => x.CreatedAt)
                .ToList();
        }

        public List<CompanyPlacementItemDto> GetCompanyPlacements(string sectionCode = null, string activeFilter = null)
        {
            var now = DateTime.Now;
            var sections = _unitOfWork.PlacementSections.GetAll().ToDictionary(s => s.Id, s => s);
            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id, c => c);

            var query = _unitOfWork.CompanyPlacements.GetAll().ToList()
                .Select(p =>
                {
                    sections.TryGetValue(p.SectionId, out var sec);
                    companies.TryGetValue(p.CompanyId, out var comp);
                    bool effective = p.IsActive
                        && p.StartAt <= now
                        && (!p.EndAt.HasValue || p.EndAt.Value >= now)
                        && comp != null && !comp.IsDeleted && comp.Status == "APPROVED";

                    return new CompanyPlacementItemDto
                    {
                        Id = p.Id,
                        CompanyId = p.CompanyId,
                        CompanyName = comp?.CompanyName ?? $"Company #{p.CompanyId}",
                        CompanyStatus = comp?.Status ?? "N/A",
                        LogoUrl = comp?.LogoUrl,
                        SectionId = p.SectionId,
                        SectionCode = sec?.Code ?? "",
                        SectionName = sec?.Name ?? "",
                        Priority = p.Priority,
                        BadgeText = p.BadgeText,
                        Source = p.Source,
                        StartAt = p.StartAt,
                        EndAt = p.EndAt,
                        IsActive = p.IsActive,
                        IsCurrentlyEffective = effective,
                        CreatedAt = p.CreatedAt
                    };
                });

            if (!string.IsNullOrWhiteSpace(sectionCode))
            {
                query = query.Where(x => string.Equals(x.SectionCode, sectionCode, StringComparison.OrdinalIgnoreCase));
            }

            if (activeFilter == "ACTIVE")
                query = query.Where(x => x.IsCurrentlyEffective);
            else if (activeFilter == "EXPIRED")
                query = query.Where(x => !x.IsActive || (x.EndAt.HasValue && x.EndAt.Value < now));

            return query.OrderByDescending(x => x.IsCurrentlyEffective)
                .ThenByDescending(x => x.Priority)
                .ThenByDescending(x => x.CreatedAt)
                .ToList();
        }

        public ServiceResult<int> AddOrUpdateJobPlacement(CreateJobPlacementDto dto, int adminUserId, string source = "ADMIN_MANUAL")
        {
            var job = _unitOfWork.Jobs.GetById(dto.JobId);
            if (job == null || job.IsDeleted)
                return ServiceResult<int>.Fail("Tin tuyển dụng không tồn tại.");
            if (job.Status != "PUBLISHED")
                return ServiceResult<int>.Fail("Chỉ có thể đề xuất tin tuyển dụng đang ở trạng thái Đang mở (PUBLISHED).");

            var section = _unitOfWork.PlacementSections.GetById(dto.SectionId);
            if (section == null || section.TargetType != "JOB")
                return ServiceResult<int>.Fail("Section không hợp lệ cho Tin tuyển dụng.");

            var existing = _unitOfWork.JobPlacements.GetAll()
                .FirstOrDefault(p => p.JobId == dto.JobId && p.SectionId == dto.SectionId);

            if (existing != null)
            {
                existing.Priority = dto.Priority;
                existing.BadgeText = string.IsNullOrWhiteSpace(dto.BadgeText) ? null : dto.BadgeText.Trim();
                existing.BadgeColor = string.IsNullOrWhiteSpace(dto.BadgeColor) ? "emerald" : dto.BadgeColor.Trim();
                existing.StartAt = dto.StartAt;
                existing.EndAt = NormalizeEndAt(dto.EndAt);
                existing.IsActive = true;
                existing.Source = source;
                existing.CreatedByUserId = adminUserId;
                _unitOfWork.JobPlacements.Update(existing);
                _unitOfWork.Complete();
                return ServiceResult<int>.Ok(existing.Id, $"Đã cập nhật đề xuất tin \"{job.Title}\" vào {section.Name}.");
            }

            var entity = new JobPlacement
            {
                JobId = dto.JobId,
                SectionId = dto.SectionId,
                Priority = dto.Priority,
                BadgeText = string.IsNullOrWhiteSpace(dto.BadgeText) ? null : dto.BadgeText.Trim(),
                BadgeColor = string.IsNullOrWhiteSpace(dto.BadgeColor) ? "emerald" : dto.BadgeColor.Trim(),
                Source = source,
                StartAt = dto.StartAt,
                EndAt = NormalizeEndAt(dto.EndAt),
                IsActive = true,
                CreatedByUserId = adminUserId,
                CreatedAt = DateTime.Now
            };
            _unitOfWork.JobPlacements.Add(entity);
            _unitOfWork.Complete();
            return ServiceResult<int>.Ok(entity.Id, $"Đã thêm tin \"{job.Title}\" vào {section.Name}.");
        }

        public ServiceResult<bool> UpdateJobPlacement(int id, CreateJobPlacementDto dto)
        {
            var entity = _unitOfWork.JobPlacements.GetById(id);
            if (entity == null) return ServiceResult<bool>.Fail("Không tìm thấy mục đề xuất.");

            var job = _unitOfWork.Jobs.GetById(dto.JobId);
            if (job == null || job.IsDeleted || job.Status != "PUBLISHED")
                return ServiceResult<bool>.Fail("Tin tuyển dụng không hợp lệ hoặc đã đóng.");

            var section = _unitOfWork.PlacementSections.GetById(dto.SectionId);
            if (section == null || section.TargetType != "JOB")
                return ServiceResult<bool>.Fail("Section không hợp lệ cho Tin tuyển dụng.");

            entity.JobId = dto.JobId;
            entity.SectionId = dto.SectionId;
            entity.Priority = dto.Priority;
            entity.BadgeText = string.IsNullOrWhiteSpace(dto.BadgeText) ? null : dto.BadgeText.Trim();
            entity.BadgeColor = string.IsNullOrWhiteSpace(dto.BadgeColor) ? "rose" : dto.BadgeColor.Trim();
            entity.EndAt = NormalizeEndAt(dto.EndAt);
            _unitOfWork.JobPlacements.Update(entity);
            _unitOfWork.Complete();
            return ServiceResult<bool>.Ok(true, $"Đã cập nhật đề xuất tin \"{job.Title}\".");
        }

        public ServiceResult<bool> UpdateJobPlacementPriority(int id, int priority, DateTime? endAt, string badgeText, string badgeColor, bool isActive)
        {
            var entity = _unitOfWork.JobPlacements.GetById(id);
            if (entity == null) return ServiceResult<bool>.Fail("Không tìm thấy mục đề xuất.");

            entity.Priority = priority;
            entity.EndAt = NormalizeEndAt(endAt);
            entity.BadgeText = string.IsNullOrWhiteSpace(badgeText) ? null : badgeText.Trim();
            entity.BadgeColor = string.IsNullOrWhiteSpace(badgeColor) ? "emerald" : badgeColor.Trim();
            entity.IsActive = isActive;
            _unitOfWork.JobPlacements.Update(entity);
            _unitOfWork.Complete();
            return ServiceResult<bool>.Ok(true, "Đã cập nhật cấu hình đề xuất tin tuyển dụng.");
        }

        public ServiceResult<bool> DeleteJobPlacement(int id)
        {
            var entity = _unitOfWork.JobPlacements.GetById(id);
            if (entity == null) return ServiceResult<bool>.Fail("Không tìm thấy mục đề xuất.");
            _unitOfWork.JobPlacements.Remove(entity);
            _unitOfWork.Complete();
            return ServiceResult<bool>.Ok(true, "Đã gỡ tin tuyển dụng khỏi Section.");
        }

        public ServiceResult<int> AddOrUpdateCompanyPlacement(CreateCompanyPlacementDto dto, int adminUserId, string source = "ADMIN_MANUAL")
        {
            var comp = _unitOfWork.Companies.GetById(dto.CompanyId);
            if (comp == null || comp.IsDeleted)
                return ServiceResult<int>.Fail("Doanh nghiệp không tồn tại.");
            if (comp.Status != "APPROVED")
                return ServiceResult<int>.Fail("Chỉ có thể đưa doanh nghiệp đã được duyệt (APPROVED) lên Section nổi bật.");

            var section = _unitOfWork.PlacementSections.GetById(dto.SectionId);
            if (section == null || section.TargetType != "COMPANY")
                return ServiceResult<int>.Fail("Section không hợp lệ cho Nhà tuyển dụng.");

            var existing = _unitOfWork.CompanyPlacements.GetAll()
                .FirstOrDefault(p => p.CompanyId == dto.CompanyId && p.SectionId == dto.SectionId);

            if (existing != null)
            {
                existing.Priority = dto.Priority;
                existing.BadgeText = string.IsNullOrWhiteSpace(dto.BadgeText) ? null : dto.BadgeText.Trim();
                existing.StartAt = dto.StartAt;
                existing.EndAt = NormalizeEndAt(dto.EndAt);
                existing.IsActive = true;
                existing.Source = source;
                existing.CreatedByUserId = adminUserId;
                _unitOfWork.CompanyPlacements.Update(existing);
                _unitOfWork.Complete();
                return ServiceResult<int>.Ok(existing.Id, $"Đã cập nhật đề xuất công ty \"{comp.CompanyName}\" vào {section.Name}.");
            }

            var entity = new CompanyPlacement
            {
                CompanyId = dto.CompanyId,
                SectionId = dto.SectionId,
                Priority = dto.Priority,
                BadgeText = string.IsNullOrWhiteSpace(dto.BadgeText) ? null : dto.BadgeText.Trim(),
                Source = source,
                StartAt = dto.StartAt,
                EndAt = NormalizeEndAt(dto.EndAt),
                IsActive = true,
                CreatedByUserId = adminUserId,
                CreatedAt = DateTime.Now
            };
            _unitOfWork.CompanyPlacements.Add(entity);
            _unitOfWork.Complete();
            return ServiceResult<int>.Ok(entity.Id, $"Đã đưa công ty \"{comp.CompanyName}\" vào {section.Name}.");
        }

        public ServiceResult<bool> UpdateCompanyPlacement(int id, CreateCompanyPlacementDto dto)
        {
            var entity = _unitOfWork.CompanyPlacements.GetById(id);
            if (entity == null) return ServiceResult<bool>.Fail("Không tìm thấy mục đề xuất.");

            var comp = _unitOfWork.Companies.GetById(dto.CompanyId);
            if (comp == null || comp.IsDeleted || comp.Status != "APPROVED")
                return ServiceResult<bool>.Fail("Doanh nghiệp không hợp lệ hoặc chưa được duyệt.");

            var section = _unitOfWork.PlacementSections.GetById(dto.SectionId);
            if (section == null || section.TargetType != "COMPANY")
                return ServiceResult<bool>.Fail("Section không hợp lệ cho Nhà tuyển dụng.");

            entity.CompanyId = dto.CompanyId;
            entity.SectionId = dto.SectionId;
            entity.Priority = dto.Priority;
            entity.BadgeText = string.IsNullOrWhiteSpace(dto.BadgeText) ? null : dto.BadgeText.Trim();
            entity.EndAt = NormalizeEndAt(dto.EndAt);
            _unitOfWork.CompanyPlacements.Update(entity);
            _unitOfWork.Complete();
            return ServiceResult<bool>.Ok(true, $"Đã cập nhật đề xuất công ty \"{comp.CompanyName}\".");
        }

        public ServiceResult<bool> UpdateCompanyPlacementPriority(int id, int priority, DateTime? endAt, string badgeText, bool isActive)
        {
            var entity = _unitOfWork.CompanyPlacements.GetById(id);
            if (entity == null) return ServiceResult<bool>.Fail("Không tìm thấy mục đề xuất.");
            entity.Priority = priority;
            entity.EndAt = NormalizeEndAt(endAt);
            entity.BadgeText = string.IsNullOrWhiteSpace(badgeText) ? null : badgeText.Trim();
            entity.IsActive = isActive;
            _unitOfWork.CompanyPlacements.Update(entity);
            _unitOfWork.Complete();
            return ServiceResult<bool>.Ok(true, "Đã cập nhật cấu hình đề xuất Nhà tuyển dụng.");
        }

        public ServiceResult<bool> DeleteCompanyPlacement(int id)
        {
            var entity = _unitOfWork.CompanyPlacements.GetById(id);
            if (entity == null) return ServiceResult<bool>.Fail("Không tìm thấy mục đề xuất.");
            _unitOfWork.CompanyPlacements.Remove(entity);
            _unitOfWork.Complete();
            return ServiceResult<bool>.Ok(true, "Đã gỡ Nhà tuyển dụng khỏi Section.");
        }

        public Dictionary<int, JobPlacementItemDto> GetEffectiveJobPlacementsBySection(string sectionCode)
        {
            return GetJobPlacements(sectionCode, "ACTIVE")
                .GroupBy(x => x.JobId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Priority).First());
        }

        public Dictionary<int, CompanyPlacementItemDto> GetEffectiveCompanyPlacementsBySection(string sectionCode)
        {
            return GetCompanyPlacements(sectionCode, "ACTIVE")
                .GroupBy(x => x.CompanyId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Priority).First());
        }

        public void DeactivatePlacementsForJob(int jobId)
        {
            var list = _unitOfWork.JobPlacements.GetAll().Where(p => p.JobId == jobId && p.IsActive).ToList();
            foreach (var p in list)
            {
                p.IsActive = false;
                _unitOfWork.JobPlacements.Update(p);
            }
            if (list.Any()) _unitOfWork.Complete();
        }

        public void DeactivatePlacementsForCompany(int companyId)
        {
            var list = _unitOfWork.CompanyPlacements.GetAll().Where(p => p.CompanyId == companyId && p.IsActive).ToList();
            foreach (var p in list)
            {
                p.IsActive = false;
                _unitOfWork.CompanyPlacements.Update(p);
            }
            if (list.Any()) _unitOfWork.Complete();
        }

        public int ExpireOutdatedPlacements()
        {
            var now = DateTime.Now;
            int count = 0;

            var expiredJobs = _unitOfWork.JobPlacements.GetAll()
                .Where(p => p.IsActive && p.EndAt.HasValue && p.EndAt.Value < now)
                .ToList();
            foreach (var p in expiredJobs)
            {
                p.IsActive = false;
                _unitOfWork.JobPlacements.Update(p);
                count++;
            }

            var expiredCompanies = _unitOfWork.CompanyPlacements.GetAll()
                .Where(p => p.IsActive && p.EndAt.HasValue && p.EndAt.Value < now)
                .ToList();
            foreach (var p in expiredCompanies)
            {
                p.IsActive = false;
                _unitOfWork.CompanyPlacements.Update(p);
                count++;
            }

            if (count > 0) _unitOfWork.Complete();
            return count;
        }
    }
}
