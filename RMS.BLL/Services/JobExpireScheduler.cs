using System;
using System.Linq;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class JobExpireScheduler
    {
        private readonly IUnitOfWork _unitOfWork;

        public JobExpireScheduler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Hàm này sẽ được Hangfire hoặc BackgroundService gọi định kỳ lúc 00:00 mỗi ngày
        public void ExpireOutdatedJobs()
        {
            // BR-S01: Auto-expire job khi qua Deadline
            var today = DateTime.Now.Date;
            
            // Tìm tất cả công việc đang mở (PUBLISHED) nhưng đã quá hạn
            var expiredJobs = _unitOfWork.Jobs.Find(j => 
                j.Status == "PUBLISHED" && 
                !j.IsDeleted &&
                j.Deadline < today
            ).ToList();

            if (expiredJobs.Any())
            {
                foreach (var job in expiredJobs)
                {
                    job.Status = "EXPIRED";
                    job.UpdatedAt = DateTime.Now;
                    _unitOfWork.Jobs.Update(job);
                }

                // Lưu tất cả thay đổi cùng 1 lúc (Transaction)
                _unitOfWork.Complete();
            }
        }
    }
}
