using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    /// <summary>
    /// Service quản lý hồ sơ ứng viên.
    /// Xử lý UC-C08 (Public Profile).
    /// </summary>
    public class CandidateService : ICandidateService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CandidateService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <inheritdoc/>
        public async Task<CandidateProfileDto> GetCandidateByUserIdAsync(int userId)
        {
            var candidate = _unitOfWork.Candidates.GetAll()
                .FirstOrDefault(c => c.UserId == userId && !c.IsDeleted);

            if (candidate == null) return null;

            var user = _unitOfWork.Users.GetById(candidate.UserId);

            // Lấy kỳ vọng nghề nghiệp nếu có
            var expectation = _unitOfWork.CandidateCareerExpectations.GetAll()
                .FirstOrDefault(ce => ce.CandidateId == candidate.Id);

            CareerExpectationDto expectationDto = null;
            if (expectation != null)
            {
                var desiredLocation = expectation.DesiredLocationId.HasValue
                    ? _unitOfWork.Locations.GetById(expectation.DesiredLocationId.Value)
                    : null;
                var desiredCategory = expectation.DesiredCategoryId.HasValue
                    ? _unitOfWork.Categories.GetById(expectation.DesiredCategoryId.Value)
                    : null;

                expectationDto = new CareerExpectationDto
                {
                    Id = expectation.Id,
                    CandidateId = expectation.CandidateId,
                    DesiredSalaryMin = expectation.DesiredSalaryMin,
                    DesiredSalaryMax = expectation.DesiredSalaryMax,
                    DesiredJobType = expectation.DesiredJobType,
                    DesiredLocationId = expectation.DesiredLocationId,
                    DesiredLocationName = desiredLocation?.Name,
                    DesiredCategoryId = expectation.DesiredCategoryId,
                    DesiredCategoryName = desiredCategory?.Name,
                    Summary = expectation.Summary,
                    UpdatedAt = expectation.UpdatedAt
                };
            }

            return new CandidateProfileDto
            {
                Id = candidate.Id,
                UserId = candidate.UserId,
                FullName = candidate.FullName,
                Phone = candidate.Phone,
                Email = user?.Email,
                AvatarUrl = candidate.AvatarUrl,
                Headline = candidate.Headline,
                JobSearchStatus = candidate.JobSearchStatus,
                IsPublicProfile = candidate.IsPublicProfile,
                CreatedAt = candidate.CreatedAt,
                CareerExpectation = expectationDto
            };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> UpdateCandidateProfileAsync(int userId, UpdateCandidateDto dto)
        {
            var candidate = _unitOfWork.Candidates.GetAll()
                .FirstOrDefault(c => c.UserId == userId && !c.IsDeleted);

            if (candidate == null)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ ứng viên." };
            }

            candidate.FullName = dto.FullName?.Trim();
            candidate.Phone = dto.Phone?.Trim();
            candidate.Headline = dto.Headline?.Trim();
            candidate.IsPublicProfile = dto.IsPublicProfile;
            candidate.JobSearchStatus = dto.JobSearchStatus;
            candidate.UpdatedAt = DateTime.Now;

            // Chỉ cập nhật AvatarUrl nếu có giá trị mới
            if (!string.IsNullOrWhiteSpace(dto.AvatarUrl))
            {
                candidate.AvatarUrl = dto.AvatarUrl.Trim();
            }

            _unitOfWork.Candidates.Update(candidate);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Cập nhật hồ sơ thành công." };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> UpdateJobSearchStatusAsync(int candidateId, bool status)
        {
            var candidate = _unitOfWork.Candidates.GetById(candidateId);
            if (candidate == null || candidate.IsDeleted)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ ứng viên." };
            }

            candidate.JobSearchStatus = status;
            candidate.UpdatedAt = DateTime.Now;
            _unitOfWork.Candidates.Update(candidate);
            _unitOfWork.Complete();

            var message = status ? "Đã bật trạng thái đang tìm việc." : "Đã tắt trạng thái đang tìm việc.";
            return new ServiceResultDto { Success = true, Message = message, Data = status };
        }

        /// <inheritdoc/>
        public async Task<List<PublicCandidateDto>> GetPublicCandidatesAsync(CandidateSearchDto searchDto)
        {
            // Chỉ lấy ứng viên có hồ sơ công khai và không bị xóa
            var candidates = _unitOfWork.Candidates.GetAll()
                .Where(c => c.IsPublicProfile && !c.IsDeleted)
                .ToList();

            // Lọc theo từ khóa (FullName, Headline)
            if (!string.IsNullOrWhiteSpace(searchDto.Keywords))
            {
                var kw = searchDto.Keywords.ToLower().Trim();
                candidates = candidates
                    .Where(c => (c.FullName != null && c.FullName.ToLower().Contains(kw))
                             || (c.Headline != null && c.Headline.ToLower().Contains(kw)))
                    .ToList();
            }

            // Lọc theo kỹ năng
            if (!string.IsNullOrWhiteSpace(searchDto.Skill))
            {
                var skill = searchDto.Skill.ToLower().Trim();
                var candidateIdsWithSkill = _unitOfWork.CandidateSkills.GetAll()
                    .Where(s => s.SkillName != null && s.SkillName.ToLower().Contains(skill))
                    .Select(s => s.CandidateId)
                    .Distinct()
                    .ToList();
                candidates = candidates.Where(c => candidateIdsWithSkill.Contains(c.Id)).ToList();
            }

            // Lấy tất cả CandidateIds sau khi lọc cơ bản
            var filteredIds = candidates.Select(c => c.Id).ToList();

            // Lọc theo kỳ vọng (DesiredLocationId, DesiredCategoryId, DesiredJobType)
            if (searchDto.DesiredLocationId.HasValue || searchDto.DesiredCategoryId.HasValue || !string.IsNullOrWhiteSpace(searchDto.DesiredJobType))
            {
                var expectations = _unitOfWork.CandidateCareerExpectations.GetAll()
                    .Where(ce => filteredIds.Contains(ce.CandidateId))
                    .ToList();

                if (searchDto.DesiredLocationId.HasValue)
                {
                    var locId = searchDto.DesiredLocationId.Value;
                    var idsWithLocation = expectations
                        .Where(ce => ce.DesiredLocationId == locId)
                        .Select(ce => ce.CandidateId)
                        .ToList();
                    candidates = candidates.Where(c => idsWithLocation.Contains(c.Id)).ToList();
                }

                if (searchDto.DesiredCategoryId.HasValue)
                {
                    var catId = searchDto.DesiredCategoryId.Value;
                    var idsWithCategory = expectations
                        .Where(ce => ce.DesiredCategoryId == catId)
                        .Select(ce => ce.CandidateId)
                        .ToList();
                    candidates = candidates.Where(c => idsWithCategory.Contains(c.Id)).ToList();
                }

                if (!string.IsNullOrWhiteSpace(searchDto.DesiredJobType))
                {
                    var jt = searchDto.DesiredJobType.ToUpper().Trim();
                    var idsWithJobType = expectations
                        .Where(ce => ce.DesiredJobType != null && (ce.DesiredJobType == jt || ce.DesiredJobType == "ANY"))
                        .Select(ce => ce.CandidateId)
                        .ToList();
                    candidates = candidates.Where(c => idsWithJobType.Contains(c.Id)).ToList();
                }
            }

            // Phân trang
            var page = searchDto.Page < 1 ? 1 : searchDto.Page;
            var pageSize = searchDto.PageSize < 1 ? 20 : searchDto.PageSize;
            var pagedCandidates = candidates
                .OrderByDescending(c => c.JobSearchStatus) // Ưu tiên đang tìm việc
                .ThenByDescending(c => c.UpdatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = new List<PublicCandidateDto>();

            foreach (var c in pagedCandidates)
            {
                // Lấy kỹ năng
                var skills = _unitOfWork.CandidateSkills.GetAll()
                    .Where(s => s.CandidateId == c.Id)
                    .Select(s => s.SkillName)
                    .ToList();

                // Lấy kinh nghiệm gần nhất
                var latestExp = _unitOfWork.CandidateExperiences.GetAll()
                    .Where(e => e.CandidateId == c.Id)
                    .OrderByDescending(e => e.StartDate)
                    .FirstOrDefault();

                // Lấy học vấn gần nhất
                var latestEdu = _unitOfWork.CandidateEducations.GetAll()
                    .Where(e => e.CandidateId == c.Id)
                    .OrderByDescending(e => e.StartDate)
                    .FirstOrDefault();

                // Lấy kỳ vọng nghề nghiệp
                var expectation = _unitOfWork.CandidateCareerExpectations.GetAll()
                    .FirstOrDefault(ce => ce.CandidateId == c.Id);

                CareerExpectationDto expectationDto = null;
                if (expectation != null)
                {
                    var desiredLoc = expectation.DesiredLocationId.HasValue
                        ? _unitOfWork.Locations.GetById(expectation.DesiredLocationId.Value)
                        : null;
                    var desiredCat = expectation.DesiredCategoryId.HasValue
                        ? _unitOfWork.Categories.GetById(expectation.DesiredCategoryId.Value)
                        : null;

                    expectationDto = new CareerExpectationDto
                    {
                        Id = expectation.Id,
                        CandidateId = expectation.CandidateId,
                        DesiredSalaryMin = expectation.DesiredSalaryMin,
                        DesiredSalaryMax = expectation.DesiredSalaryMax,
                        DesiredJobType = expectation.DesiredJobType,
                        DesiredLocationId = expectation.DesiredLocationId,
                        DesiredLocationName = desiredLoc?.Name,
                        DesiredCategoryId = expectation.DesiredCategoryId,
                        DesiredCategoryName = desiredCat?.Name,
                        Summary = expectation.Summary,
                        UpdatedAt = expectation.UpdatedAt
                    };
                }

                result.Add(new PublicCandidateDto
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    AvatarUrl = c.AvatarUrl,
                    Headline = c.Headline,
                    JobSearchStatus = c.JobSearchStatus,
                    Skills = skills,
                    LatestExperience = latestExp != null
                        ? $"{latestExp.Position} tại {latestExp.CompanyName}"
                        : null,
                    LatestEducation = latestEdu != null
                        ? $"{latestEdu.Major} - {latestEdu.SchoolName}"
                        : null,
                    CareerExpectation = expectationDto
                });
            }

            return result;
        }
    }
}
