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
    /// Service quản lý Follow Company (Theo dõi Công ty).
    /// Xử lý nghiệp vụ UC-C07.
    /// </summary>
    public class FollowCompanyService : IFollowCompanyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FollowCompanyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> FollowCompanyAsync(int candidateId, int companyId)
        {
            // Kiểm tra đã follow chưa
            var existing = _unitOfWork.CandidateFollowedCompanies.GetAll()
                .FirstOrDefault(f => f.CandidateId == candidateId && f.CompanyId == companyId);

            if (existing != null)
            {
                return new ServiceResultDto { Success = true, Message = "Bạn đã follow công ty này rồi.", Data = true };
            }

            var follow = new CandidateFollowedCompany
            {
                CandidateId = candidateId,
                CompanyId = companyId,
                FollowedAt = DateTime.Now
            };

            _unitOfWork.CandidateFollowedCompanies.Add(follow);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Đã follow công ty thành công.", Data = true };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> UnfollowCompanyAsync(int candidateId, int companyId)
        {
            var existing = _unitOfWork.CandidateFollowedCompanies.GetAll()
                .FirstOrDefault(f => f.CandidateId == candidateId && f.CompanyId == companyId);

            if (existing == null)
            {
                return new ServiceResultDto { Success = true, Message = "Bạn chưa follow công ty này.", Data = false };
            }

            _unitOfWork.CandidateFollowedCompanies.Remove(existing);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Đã unfollow công ty.", Data = false };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> ToggleFollowAsync(int candidateId, int companyId)
        {
            // Kiểm tra công ty tồn tại
            var company = _unitOfWork.Companies.GetById(companyId);
            if (company == null || company.IsDeleted)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy công ty." };
            }

            var existing = _unitOfWork.CandidateFollowedCompanies.GetAll()
                .FirstOrDefault(f => f.CandidateId == candidateId && f.CompanyId == companyId);

            if (existing != null)
            {
                // Đang follow → unfollow
                _unitOfWork.CandidateFollowedCompanies.Remove(existing);
                _unitOfWork.Complete();
                return new ServiceResultDto
                {
                    Success = true,
                    Message = $"Đã unfollow {company.CompanyName}.",
                    Data = false  // isFollowing = false sau thao tác
                };
            }
            else
            {
                // Chưa follow → follow
                var follow = new CandidateFollowedCompany
                {
                    CandidateId = candidateId,
                    CompanyId = companyId,
                    FollowedAt = DateTime.Now
                };
                _unitOfWork.CandidateFollowedCompanies.Add(follow);
                _unitOfWork.Complete();
                return new ServiceResultDto
                {
                    Success = true,
                    Message = $"Đã follow {company.CompanyName}.",
                    Data = true  // isFollowing = true sau thao tác
                };
            }
        }

        /// <inheritdoc/>
        public async Task<List<int>> GetFollowedCompanyIdsAsync(int candidateId)
        {
            return _unitOfWork.CandidateFollowedCompanies.GetAll()
                .Where(f => f.CandidateId == candidateId)
                .Select(f => f.CompanyId)
                .ToList();
        }

        /// <inheritdoc/>
        public async Task<bool> IsFollowingAsync(int candidateId, int companyId)
        {
            return _unitOfWork.CandidateFollowedCompanies.GetAll()
                .Any(f => f.CandidateId == candidateId && f.CompanyId == companyId);
        }

        /// <inheritdoc/>
        public async Task NotifyFollowersAsync(int companyId, int jobId)
        {
            // Lấy job và company
            var job = _unitOfWork.Jobs.GetById(jobId);
            var company = _unitOfWork.Companies.GetById(companyId);
            if (job == null || company == null) return;

            // Lấy tất cả ứng viên đang follow công ty này
            var followers = _unitOfWork.CandidateFollowedCompanies.GetAll()
                .Where(f => f.CompanyId == companyId)
                .ToList();

            foreach (var follower in followers)
            {
                var candidate = _unitOfWork.Candidates.GetById(follower.CandidateId);
                if (candidate == null || candidate.IsDeleted) continue;

                // BR-C14: Tạo notification in-app cho ứng viên
                var notification = new Notification
                {
                    UserId = candidate.UserId,
                    Title = $"{company.CompanyName} vừa đăng tin tuyển dụng mới!",
                    Content = $"Vị trí \"{job.Title}\" vừa được {company.CompanyName} đăng tuyển. Xem ngay để không bỏ lỡ!",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };

                _unitOfWork.Notifications.Add(notification);
            }

            _unitOfWork.Complete();
        }
    }
}
