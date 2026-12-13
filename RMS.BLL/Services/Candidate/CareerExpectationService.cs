using System;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    /// <summary>
    /// Service quản lý kỳ vọng nghề nghiệp của ứng viên.
    /// Xử lý nghiệp vụ UC-C09.
    /// Dùng Upsert (Insert or Update) vì mỗi ứng viên chỉ có 1 bản ghi.
    /// </summary>
    public class CareerExpectationService : ICareerExpectationService
    {
        private readonly IUnitOfWork _unitOfWork;

        // Các giá trị hợp lệ cho DesiredJobType (BR-C21)
        private static readonly string[] ValidJobTypes = { "FULL_TIME", "PART_TIME", "REMOTE", "ANY" };

        public CareerExpectationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <inheritdoc/>
        public async Task<CareerExpectationDto> GetExpectationAsync(int candidateId)
        {
            var expectation = _unitOfWork.CandidateCareerExpectations.GetAll()
                .FirstOrDefault(ce => ce.CandidateId == candidateId);

            if (expectation == null) return null;

            string locationName = null;
            if (expectation.DesiredLocationId.HasValue)
            {
                var loc = _unitOfWork.Locations.GetById(expectation.DesiredLocationId.Value);
                locationName = loc?.Name;
            }

            string categoryName = null;
            if (expectation.DesiredCategoryId.HasValue)
            {
                var cat = _unitOfWork.Categories.GetById(expectation.DesiredCategoryId.Value);
                categoryName = cat?.Name;
            }

            string subCategoryName = null;
            if (expectation.DesiredSubCategoryId.HasValue)
            {
                var sub = _unitOfWork.SubCategories.GetById(expectation.DesiredSubCategoryId.Value);
                subCategoryName = sub?.Name;
            }

            return new CareerExpectationDto
            {
                Id = expectation.Id,
                CandidateId = expectation.CandidateId,
                DesiredSalaryMin = expectation.DesiredSalaryMin,
                DesiredSalaryMax = expectation.DesiredSalaryMax,
                DesiredJobType = expectation.DesiredJobType,
                DesiredLocationId = expectation.DesiredLocationId,
                DesiredLocationName = locationName,
                DesiredCategoryId = expectation.DesiredCategoryId,
                DesiredCategoryName = categoryName,
                DesiredSubCategoryId = expectation.DesiredSubCategoryId,
                DesiredSubCategoryName = subCategoryName,
                Summary = expectation.Summary,
                UpdatedAt = expectation.UpdatedAt
            };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> UpsertExpectationAsync(int candidateId, UpsertCareerExpectationDto dto)
        {
            // Kiểm tra ứng viên tồn tại
            var candidate = _unitOfWork.Candidates.GetById(candidateId);
            if (candidate == null || candidate.IsDeleted)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ ứng viên." };
            }

            // BR-C20: DesiredSalaryMin <= DesiredSalaryMax nếu cả hai được điền
            if (dto.DesiredSalaryMin.HasValue && dto.DesiredSalaryMax.HasValue)
            {
                if (dto.DesiredSalaryMin.Value > dto.DesiredSalaryMax.Value)
                {
                    return new ServiceResultDto
                    {
                        Success = false,
                        Message = "Mức lương tối thiểu không được lớn hơn mức lương tối đa."
                    };
                }
            }

            // BR-C21: Validate DesiredJobType
            if (!string.IsNullOrWhiteSpace(dto.DesiredJobType) &&
                !ValidJobTypes.Contains(dto.DesiredJobType.ToUpper()))
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Loại hình công việc mong muốn không hợp lệ. Chọn: FULL_TIME, PART_TIME, REMOTE, hoặc ANY."
                };
            }

            // Upsert: tìm bản ghi hiện có
            var existing = _unitOfWork.CandidateCareerExpectations.GetAll()
                .FirstOrDefault(ce => ce.CandidateId == candidateId);

            if (existing != null)
            {
                // Cập nhật bản ghi hiện có
                existing.DesiredSalaryMin = dto.DesiredSalaryMin;
                existing.DesiredSalaryMax = dto.DesiredSalaryMax;
                existing.DesiredJobType = string.IsNullOrWhiteSpace(dto.DesiredJobType)
                    ? null
                    : dto.DesiredJobType.ToUpper().Trim();
                existing.DesiredLocationId = dto.DesiredLocationId;
                existing.DesiredCategoryId = dto.DesiredCategoryId;
                existing.DesiredSubCategoryId = dto.DesiredSubCategoryId;
                existing.Summary = dto.Summary?.Trim();
                existing.UpdatedAt = DateTime.Now;

                _unitOfWork.CandidateCareerExpectations.Update(existing);
                _unitOfWork.Complete();

                return new ServiceResultDto { Success = true, Message = "Cập nhật kỳ vọng nghề nghiệp thành công." };
            }
            else
            {
                // Tạo mới
                var newExpectation = new CandidateCareerExpectation
                {
                    CandidateId = candidateId,
                    DesiredSalaryMin = dto.DesiredSalaryMin,
                    DesiredSalaryMax = dto.DesiredSalaryMax,
                    DesiredJobType = string.IsNullOrWhiteSpace(dto.DesiredJobType)
                        ? null
                        : dto.DesiredJobType.ToUpper().Trim(),
                    DesiredLocationId = dto.DesiredLocationId,
                    DesiredCategoryId = dto.DesiredCategoryId,
                    DesiredSubCategoryId = dto.DesiredSubCategoryId,
                    Summary = dto.Summary?.Trim(),
                    UpdatedAt = DateTime.Now
                };

                _unitOfWork.CandidateCareerExpectations.Add(newExpectation);
                _unitOfWork.Complete();

                return new ServiceResultDto { Success = true, Message = "Lưu kỳ vọng nghề nghiệp thành công.", Data = newExpectation.Id };
            }
        }
    }
}
