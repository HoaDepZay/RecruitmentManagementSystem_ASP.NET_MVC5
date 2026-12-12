using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    /// <summary>
    /// Service quản lý đánh giá công ty bởi ứng viên.
    /// Xử lý nghiệp vụ UC-C06.
    /// </summary>
    public class CompanyReviewService : ICompanyReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CompanyReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <inheritdoc/>
        public async Task<List<CompanyReviewDto>> GetReviewsForCompanyAsync(int companyId)
        {
            var reviews = _unitOfWork.CompanyReviews.GetAll()
                .Where(r => r.CompanyId == companyId && r.Status == "VISIBLE")
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            var result = new List<CompanyReviewDto>();
            foreach (var r in reviews)
            {
                // BR-C09: Nếu IsAnonymous = true, không trả về tên ứng viên
                string candidateName = null;
                if (!r.IsAnonymous)
                {
                    var candidate = _unitOfWork.Candidates.GetById(r.CandidateId);
                    candidateName = candidate?.FullName;
                }

                result.Add(MapToDto(r, candidateName, null));
            }

            return result;
        }

        /// <inheritdoc/>
        public async Task<CompanyReviewDto> GetCandidateReviewForCompanyAsync(int candidateId, int companyId)
        {
            var review = _unitOfWork.CompanyReviews.GetAll()
                .FirstOrDefault(r => r.CandidateId == candidateId && r.CompanyId == companyId);

            if (review == null) return null;

            var candidate = _unitOfWork.Candidates.GetById(review.CandidateId);
            return MapToDto(review, candidate?.FullName, null);
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> CreateReviewAsync(int candidateId, CreateCompanyReviewDto dto)
        {
            // Kiểm tra ứng viên tồn tại
            var candidate = _unitOfWork.Candidates.GetById(candidateId);
            if (candidate == null || candidate.IsDeleted)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ ứng viên." };
            }

            // Kiểm tra công ty tồn tại
            var company = _unitOfWork.Companies.GetById(dto.CompanyId);
            if (company == null || company.IsDeleted)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy thông tin công ty." };
            }

            // BR-C06: Ứng viên phải có ít nhất 1 Application vào công ty này
            var hasApplied = _unitOfWork.Applications.GetAll()
                .Any(a => a.CandidateId == candidateId && !a.IsDeleted &&
                          _unitOfWork.Jobs.GetAll()
                              .Any(j => j.Id == a.JobId && j.CompanyId == dto.CompanyId));

            if (!hasApplied)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Bạn cần ứng tuyển vào công ty này trước khi có thể đánh giá."
                };
            }

            // BR-C07: Mỗi ứng viên chỉ review 1 lần / 1 công ty
            var existingReview = _unitOfWork.CompanyReviews.GetAll()
                .FirstOrDefault(r => r.CandidateId == candidateId && r.CompanyId == dto.CompanyId);

            if (existingReview != null)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Bạn đã đánh giá công ty này rồi. Vui lòng chỉnh sửa đánh giá hiện có."
                };
            }

            // BR-C08: Rating bắt buộc từ 1 đến 5
            if (dto.Rating < 1 || dto.Rating > 5)
            {
                return new ServiceResultDto { Success = false, Message = "Rating phải từ 1 đến 5 sao." };
            }

            var review = new CompanyReview
            {
                CandidateId = candidateId,
                CompanyId = dto.CompanyId,
                Rating = dto.Rating,
                Title = dto.Title?.Trim(),
                Content = dto.Content?.Trim(),
                IsAnonymous = dto.IsAnonymous,
                Status = "VISIBLE",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _unitOfWork.CompanyReviews.Add(review);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Đánh giá công ty đã được ghi nhận.", Data = review.Id };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> UpdateReviewAsync(int reviewId, int candidateId, UpdateCompanyReviewDto dto)
        {
            var review = _unitOfWork.CompanyReviews.GetById(reviewId);
            if (review == null || review.CandidateId != candidateId)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy đánh giá." };
            }

            // BR-C08: Rating bắt buộc từ 1 đến 5
            if (dto.Rating < 1 || dto.Rating > 5)
            {
                return new ServiceResultDto { Success = false, Message = "Rating phải từ 1 đến 5 sao." };
            }

            review.Rating = dto.Rating;
            review.Title = dto.Title?.Trim();
            review.Content = dto.Content?.Trim();
            review.IsAnonymous = dto.IsAnonymous;
            review.UpdatedAt = DateTime.Now;

            _unitOfWork.CompanyReviews.Update(review);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Cập nhật đánh giá thành công." };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> HideReviewAsync(int reviewId)
        {
            var review = _unitOfWork.CompanyReviews.GetById(reviewId);
            if (review == null)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy đánh giá." };
            }

            review.Status = "HIDDEN";
            review.UpdatedAt = DateTime.Now;
            _unitOfWork.CompanyReviews.Update(review);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Đã ẩn đánh giá." };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> ShowReviewAsync(int reviewId)
        {
            var review = _unitOfWork.CompanyReviews.GetById(reviewId);
            if (review == null)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy đánh giá." };
            }

            review.Status = "VISIBLE";
            review.UpdatedAt = DateTime.Now;
            _unitOfWork.CompanyReviews.Update(review);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Đã hiện đánh giá." };
        }

        /// <inheritdoc/>
        public async Task<CompanyRatingSummaryDto> GetRatingSummaryAsync(int companyId)
        {
            // BR-C11: Chỉ tính các review có Status = 'VISIBLE'
            var visibleReviews = _unitOfWork.CompanyReviews.GetAll()
                .Where(r => r.CompanyId == companyId && r.Status == "VISIBLE")
                .ToList();

            if (!visibleReviews.Any())
            {
                return new CompanyRatingSummaryDto
                {
                    CompanyId = companyId,
                    AverageRating = 0,
                    TotalReviews = 0
                };
            }

            return new CompanyRatingSummaryDto
            {
                CompanyId = companyId,
                AverageRating = Math.Round(visibleReviews.Average(r => r.Rating), 1),
                TotalReviews = visibleReviews.Count,
                FiveStars = visibleReviews.Count(r => r.Rating == 5),
                FourStars = visibleReviews.Count(r => r.Rating == 4),
                ThreeStars = visibleReviews.Count(r => r.Rating == 3),
                TwoStars = visibleReviews.Count(r => r.Rating == 2),
                OneStar = visibleReviews.Count(r => r.Rating == 1)
            };
        }

        // Hàm helper map entity → DTO
        private CompanyReviewDto MapToDto(CompanyReview r, string candidateName, string companyName)
        {
            return new CompanyReviewDto
            {
                Id = r.Id,
                CandidateId = r.CandidateId,
                CandidateName = r.IsAnonymous ? null : candidateName,
                CompanyId = r.CompanyId,
                CompanyName = companyName,
                Rating = r.Rating,
                Title = r.Title,
                Content = r.Content,
                IsAnonymous = r.IsAnonymous,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            };
        }
    }
}
