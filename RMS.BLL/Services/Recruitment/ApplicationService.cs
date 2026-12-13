using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.BLL.Helpers;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class ApplicationService : IApplicationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;

        public ApplicationService(IUnitOfWork unitOfWork, IEmailService emailService, INotificationService notificationService = null)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _notificationService = notificationService;
        }

        public async Task<ServiceResultDto> ApplyJobAsync(ApplyJobDto dto, int candidateUserId)
        {
            var candidate = _unitOfWork.Candidates.GetAll()
                .FirstOrDefault(c => c.UserId == candidateUserId && !c.IsDeleted);

            if (candidate == null)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy thông tin hồ sơ ứng viên." };
            }

            var job = _unitOfWork.Jobs.GetById(dto.JobId);
            if (job == null || job.IsDeleted)
            {
                return new ServiceResultDto { Success = false, Message = "Tin tuyển dụng không tồn tại." };
            }

            if (job.Status != "PUBLISHED" || job.Deadline.Date < DateTime.Today)
            {
                return new ServiceResultDto { Success = false, Message = "Tin tuyển dụng này đã đóng hoặc đã hết hạn nộp hồ sơ." };
            }

            // Check duplicate application
            var existingApp = _unitOfWork.Applications.GetAll()
                .FirstOrDefault(a => a.JobId == dto.JobId && a.CandidateId == candidate.Id && !a.IsDeleted);

            if (existingApp != null)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Bạn đã ứng tuyển vào vị trí này rồi. Vui lòng theo dõi tiến độ trong mục Hồ sơ ứng tuyển."
                };
            }

            // Determine CV
            int cvId = 0;
            if (dto.CvId.HasValue && dto.CvId.Value > 0)
            {
                var cv = _unitOfWork.CandidateCvs.GetById(dto.CvId.Value);
                if (cv != null && !cv.IsDeleted && cv.CandidateId == candidate.Id)
                {
                    cvId = cv.Id;
                }
            }

            if (cvId == 0)
            {
                var defaultCv = _unitOfWork.CandidateCvs.GetAll()
                    .Where(c => c.CandidateId == candidate.Id && !c.IsDeleted)
                    .OrderByDescending(c => c.IsDefault)
                    .ThenByDescending(c => c.CreatedAt)
                    .FirstOrDefault();

                if (defaultCv == null)
                {
                    return new ServiceResultDto
                    {
                        Success = false,
                        Message = "Bạn chưa có bản CV nào trong hệ thống. Vui lòng tạo hoặc tải lên CV trước khi nộp đơn."
                    };
                }
                cvId = defaultCv.Id;
            }

            var application = new Application
            {
                JobId = job.Id,
                CandidateId = candidate.Id,
                CvId = cvId,
                CoverLetter = dto.CoverLetter?.Trim(),
                Status = "PENDING",
                IsDeleted = false,
                AppliedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _unitOfWork.Applications.Add(application);
            _unitOfWork.Complete();

            // Insert initial history
            var history = new ApplicationHistory
            {
                ApplicationId = application.Id,
                OldStatus = null,
                NewStatus = "PENDING",
                Note = "Ứng viên nộp hồ sơ",
                CreatedAt = DateTime.Now
            };
            _unitOfWork.ApplicationHistories.Add(history);
            _unitOfWork.Complete();

            // UC-E15: Gửi thông báo realtime (SignalR) + lưu bảng Notifications cho toàn bộ nhân sự công ty
            if (_notificationService != null)
            {
                await _notificationService.CreateCompanyNotificationAsync(
                    job.CompanyId,
                    "Hồ sơ ứng tuyển mới",
                    $"Ứng viên {candidate.FullName} vừa nộp hồ sơ vào vị trí \"{job.Title}\".",
                    $"/Employer/Job/Candidates/{job.Id}");
            }

            // Send confirmation email to candidate
            try
            {
                var candidateUser = _unitOfWork.Users.GetById(candidateUserId);
                var company = _unitOfWork.Companies.GetById(job.CompanyId);

                if (candidateUser != null)
                {
                    var subject = $"[Xác nhận ứng tuyển] Bạn đã nộp hồ sơ vào vị trí {job.Title} - {company?.CompanyName}";
                    var body = $@"
                        <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:600px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                            <h2 style='color:#2563eb;'>Ứng tuyển thành công!</h2>
                            <p>Xin chào <b>{candidate.FullName}</b>,</p>
                            <p>Hệ thống xác nhận bạn đã nộp hồ sơ ứng tuyển thành công cho vị trí: <b style='color:#1d4ed8;'>{job.Title}</b> tại <b>{company?.CompanyName}</b>.</p>
                            <div style='background-color:#f8fafc;border-left:4px solid #2563eb;padding:16px;margin:20px 0;'>
                                <p style='margin:4px 0;'><b>Vị trí:</b> {job.Title}</p>
                                <p style='margin:4px 0;'><b>Công ty:</b> {company?.CompanyName}</p>
                                <p style='margin:4px 0;'><b>Thời gian nộp:</b> {DateTime.Now:dd/MM/yyyy HH:mm}</p>
                                <p style='margin:4px 0;'><b>Trạng thái:</b> <span style='color:#2563eb;font-weight:bold;'>Chờ nhà tuyển dụng tiếp nhận</span></p>
                            </div>
                            <p>Nhà tuyển dụng sẽ xem xét hồ sơ của bạn và phản hồi kết quả qua email sớm nhất.</p>
                            <p style='margin-top:24px;'><a href='http://localhost:50993/Candidate/Applications' style='background-color:#2563eb;color:#fff;padding:10px 20px;text-decoration:none;border-radius:6px;font-weight:bold;display:inline-block;'>Theo dõi tiến độ hồ sơ</a></p>
                        </div>";

                    await _emailService.SendEmailAsync(candidateUser.Email, subject, body);
                }
            }
            catch
            {
                // Non-blocking email dispatch failure
            }

            return new ServiceResultDto
            {
                Success = true,
                Message = "Nộp hồ sơ ứng tuyển thành công! Nhà tuyển dụng sẽ phản hồi sớm nhất."
            };
        }

        public async Task<List<JobApplicationItemDto>> GetJobApplicationsAsync(int jobId, int companyId, string statusFilter = null)
        {
            var job = _unitOfWork.Jobs.GetById(jobId);
            if (job == null || job.CompanyId != companyId || job.IsDeleted)
            {
                return new List<JobApplicationItemDto>();
            }

            var apps = _unitOfWork.Applications.GetAll()
                .Where(a => a.JobId == jobId && !a.IsDeleted)
                .ToList();

            if (!string.IsNullOrEmpty(statusFilter))
            {
                apps = apps.Where(a => a.Status.Equals(statusFilter, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var candidateIds = apps.Select(a => a.CandidateId).Distinct().ToList();
            var candidates = _unitOfWork.Candidates.GetAll()
                .Where(c => candidateIds.Contains(c.Id))
                .ToDictionary(c => c.Id);

            var userIds = candidates.Values.Select(c => c.UserId).Distinct().ToList();
            var users = _unitOfWork.Users.GetAll()
                .Where(u => userIds.Contains(u.Id))
                .ToDictionary(u => u.Id);

            var cvIds = apps.Select(a => a.CvId).Distinct().ToList();
            var cvs = _unitOfWork.CandidateCvs.GetAll()
                .Where(c => cvIds.Contains(c.Id))
                .ToDictionary(c => c.Id);

            var result = new List<JobApplicationItemDto>();

            foreach (var a in apps)
            {
                candidates.TryGetValue(a.CandidateId, out var cand);
                User candUser = null;
                if (cand != null) users.TryGetValue(cand.UserId, out candUser);
                cvs.TryGetValue(a.CvId, out var cv);

                result.Add(new JobApplicationItemDto
                {
                    Id = a.Id,
                    JobId = a.JobId,
                    JobTitle = job.Title,
                    CandidateId = a.CandidateId,
                    CandidateName = cand?.FullName ?? "Ứng viên",
                    CandidateEmail = candUser?.Email ?? "—",
                    CandidatePhone = cand?.Phone ?? "—",
                    CvId = a.CvId,
                    CvName = cv?.CvName ?? "CV Ứng tuyển",
                    CvUrl = cv?.FileUrl ?? "#",
                    CoverLetter = a.CoverLetter,
                    Status = a.Status,
                    EmployerNote = a.EmployerNote,
                    AppliedAt = a.AppliedAt,
                    UpdatedAt = a.UpdatedAt
                });
            }

            return result.OrderByDescending(a => a.AppliedAt).ToList();
        }

        public async Task<JobApplicationItemDto> GetApplicationDetailAsync(int applicationId, int companyId, int userId)
        {
            var application = _unitOfWork.Applications.GetById(applicationId);
            if (application == null || application.IsDeleted)
            {
                return null;
            }

            var job = _unitOfWork.Jobs.GetById(application.JobId);
            if (job == null || job.CompanyId != companyId)
            {
                return null;
            }

            // AUTO-TRANSITION TO 'VIEWED' if currently 'PENDING'
            if (application.Status == "PENDING")
            {
                application.Status = "VIEWED";
                application.UpdatedAt = DateTime.Now;
                _unitOfWork.Applications.Update(application);

                var history = new ApplicationHistory
                {
                    ApplicationId = application.Id,
                    OldStatus = "PENDING",
                    NewStatus = "VIEWED",
                    Note = "Nhà tuyển dụng đã mở xem CV",
                    CreatedAt = DateTime.Now
                };
                _unitOfWork.ApplicationHistories.Add(history);
                _unitOfWork.Complete();
            }

            var candidate = _unitOfWork.Candidates.GetById(application.CandidateId);
            var candidateUser = candidate != null ? _unitOfWork.Users.GetById(candidate.UserId) : null;
            var cv = _unitOfWork.CandidateCvs.GetById(application.CvId);

            return new JobApplicationItemDto
            {
                Id = application.Id,
                JobId = application.JobId,
                JobTitle = job.Title,
                CandidateId = application.CandidateId,
                CandidateName = candidate?.FullName ?? "Ứng viên",
                CandidateEmail = candidateUser?.Email ?? "—",
                CandidatePhone = candidate?.Phone ?? "—",
                CvId = application.CvId,
                CvName = cv?.CvName ?? "CV Ứng tuyển",
                CvUrl = cv?.FileUrl ?? "#",
                CoverLetter = application.CoverLetter,
                Status = application.Status,
                EmployerNote = application.EmployerNote,
                AppliedAt = application.AppliedAt,
                UpdatedAt = application.UpdatedAt
            };
        }

        public Task<List<InterviewCalendarEventDto>> GetEmployerInterviewCalendarAsync(int companyId)
        {
            var companyJobs = _unitOfWork.Jobs.GetAll()
                .Where(job => job.CompanyId == companyId && !job.IsDeleted)
                .ToDictionary(job => job.Id);
            var applications = _unitOfWork.Applications.GetAll()
                .Where(application => !application.IsDeleted
                    && string.Equals(application.Status, "INTERVIEW", System.StringComparison.OrdinalIgnoreCase)
                    && companyJobs.ContainsKey(application.JobId))
                .ToList();
            var applicationIds = applications.Select(application => application.Id).ToHashSet();
            var latestInvitations = _unitOfWork.ApplicationHistories.GetAll()
                .Where(history => applicationIds.Contains(history.ApplicationId)
                    && string.Equals(history.NewStatus, "INTERVIEW", System.StringComparison.OrdinalIgnoreCase))
                .GroupBy(history => history.ApplicationId)
                .ToDictionary(group => group.Key, group => group.OrderByDescending(history => history.CreatedAt).First());
            var candidateIds = applications.Select(application => application.CandidateId).ToHashSet();
            var candidates = _unitOfWork.Candidates.GetAll()
                .Where(candidate => candidateIds.Contains(candidate.Id) && !candidate.IsDeleted)
                .ToDictionary(candidate => candidate.Id);
            var userIds = candidates.Values.Select(candidate => candidate.UserId).ToHashSet();
            var users = _unitOfWork.Users.GetAll()
                .Where(user => userIds.Contains(user.Id))
                .ToDictionary(user => user.Id);

            var events = new List<InterviewCalendarEventDto>();
            foreach (var application in applications)
            {
                if (!candidates.TryGetValue(application.CandidateId, out var candidate)) continue;
                latestInvitations.TryGetValue(application.Id, out var invitationHistory);
                var invitation = InterviewInvitationParser.Parse(invitationHistory?.Note ?? application.EmployerNote);
                var hasSchedule = TryParseInterviewTime(invitation.InterviewTime, out var startsAt);

                users.TryGetValue(candidate.UserId, out var user);
                var job = companyJobs[application.JobId];
                events.Add(new InterviewCalendarEventDto
                {
                    ApplicationId = application.Id,
                    CandidateId = candidate.Id,
                    CandidateName = candidate.FullName ?? "Ứng viên",
                    CandidateEmail = user?.Email,
                    JobId = job.Id,
                    JobTitle = job.Title,
                    StartsAt = hasSchedule ? startsAt : null,
                    InterviewType = invitation.InterviewType,
                    InterviewLocation = invitation.InterviewLocation,
                    Note = invitation.Note
                });
            }

            return Task.FromResult(events.OrderBy(item => item.StartsAt ?? DateTime.MaxValue).ToList());
        }

        private static bool TryParseInterviewTime(string value, out System.DateTime startsAt)
        {
            var formats = new[]
            {
                "yyyy-MM-dd HH:mm",
                "yyyy-MM-dd H:mm",
                "dd/MM/yyyy HH:mm",
                "d/M/yyyy H:mm",
                "HH:mm, dd/MM/yyyy",
                "H:mm, d/M/yyyy"
            };

            return System.DateTime.TryParseExact(value?.Trim(), formats, CultureInfo.InvariantCulture,
                       DateTimeStyles.AllowWhiteSpaces, out startsAt)
                   || System.DateTime.TryParse(value, CultureInfo.GetCultureInfo("vi-VN"), DateTimeStyles.AllowWhiteSpaces, out startsAt)
                   || System.DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out startsAt);
        }

        public async Task<ServiceResultDto> UpdateApplicationStatusAsync(UpdateApplicationStatusDto dto, int companyId, int userId)
        {
            var application = _unitOfWork.Applications.GetById(dto.ApplicationId);
            if (application == null || application.IsDeleted)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ ứng tuyển." };
            }

            var job = _unitOfWork.Jobs.GetById(application.JobId);
            if (job == null || job.CompanyId != companyId)
            {
                return new ServiceResultDto { Success = false, Message = "Bạn không có quyền thao tác trên hồ sơ này." };
            }

            var normalizedStatus = (dto.NewStatus ?? string.Empty).Trim().ToUpper();
            if (normalizedStatus != "VIEWED" && normalizedStatus != "INTERVIEW" && normalizedStatus != "OFFERED" && normalizedStatus != "HIRED" && normalizedStatus != "REJECTED")
            {
                return new ServiceResultDto { Success = false, Message = "Trạng thái mới không hợp lệ." };
            }

            if (normalizedStatus == "OFFERED")
            {
                var offerGate = ValidateOfferEligibility(application);
                if (offerGate != null) return offerGate;
            }

            var oldStatus = application.Status;
            application.Status = normalizedStatus;
            application.UpdatedAt = DateTime.Now;

            string historyNote = dto.Note;
            if (normalizedStatus == "INTERVIEW")
            {
                historyNote = $"Mời phỏng vấn ({dto.InterviewType}): {dto.InterviewTime} tại {dto.InterviewLocation}. Ghi chú: {dto.Note}";
                application.EmployerNote = historyNote;
            }
            else if (normalizedStatus == "OFFERED")
            {
                historyNote = string.IsNullOrWhiteSpace(dto.Note) ? "Đã gửi thư mời nhận việc (Offer)" : dto.Note;
                application.EmployerNote = $"Đã gửi Offer: {historyNote}";
            }
            else if (normalizedStatus == "HIRED")
            {
                historyNote = string.IsNullOrWhiteSpace(dto.Note) ? "Ứng viên đã xác nhận nhận việc (Onboard)" : dto.Note;
                application.EmployerNote = $"Đã tuyển dụng: {historyNote}";
            }
            else if (normalizedStatus == "REJECTED")
            {
                historyNote = string.IsNullOrWhiteSpace(dto.Note) ? "Hồ sơ chưa phù hợp tiêu chí tuyển dụng" : dto.Note;
                application.EmployerNote = $"Từ chối: {historyNote}";
            }

            _unitOfWork.Applications.Update(application);

            var history = new ApplicationHistory
            {
                ApplicationId = application.Id,
                OldStatus = oldStatus,
                NewStatus = normalizedStatus,
                Note = historyNote,
                CreatedAt = DateTime.Now
            };
            _unitOfWork.ApplicationHistories.Add(history);
            _unitOfWork.Complete();

            // SEND AUTOMATED NOTIFICATION EMAILS
            if (dto.SendEmail)
            {
                var candidate = _unitOfWork.Candidates.GetById(application.CandidateId);
                var candidateUser = candidate != null ? _unitOfWork.Users.GetById(candidate.UserId) : null;
                var company = _unitOfWork.Companies.GetById(companyId);

                if (candidateUser != null && !string.IsNullOrWhiteSpace(candidateUser.Email))
                {
                    try
                    {
                        if (normalizedStatus == "INTERVIEW")
                        {
                            var subject = $"[Thư mời phỏng vấn] Vị trí {job.Title} - {company?.CompanyName}";
                            var body = $@"
                                <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:620px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                                    <h2 style='color:#2563eb;'>THƯ MỜI PHỎNG VẤN</h2>
                                    <p>Xin chào <b>{candidate.FullName}</b>,</p>
                                    <p>Bộ phận Tuyển dụng của <b>{company?.CompanyName}</b> xin chúc mừng bạn! Sau khi xem xét hồ sơ, chúng tôi nhận thấy trình độ và kinh nghiệm của bạn rất phù hợp với vị trí: <b style='color:#1d4ed8;'>{job.Title}</b>.</p>
                                    <p>Chúng tôi trân trọng kính mời bạn tham gia buổi phỏng vấn với thông tin chi tiết như sau:</p>
                                    
                                    <div style='background-color:#eff6ff;border-left:4px solid #2563eb;padding:16px;margin:20px 0;border-radius:0 8px 8px 0;'>
                                        <p style='margin:6px 0;'>📅 <b>Thời gian:</b> <span style='color:#1e40af;font-weight:bold;'>{dto.InterviewTime}</span></p>
                                        <p style='margin:6px 0;'>💼 <b>Hình thức:</b> {dto.InterviewType}</p>
                                        <p style='margin:6px 0;'>📍 <b>Địa điểm / Link họp:</b> <span style='color:#1e40af;font-weight:bold;'>{dto.InterviewLocation}</span></p>
                                        {(string.IsNullOrWhiteSpace(dto.Note) ? "" : $"<p style='margin:6px 0;'>📝 <b>Ghi chú:</b> {dto.Note}</p>")}
                                    </div>
                                    
                                    <p>Vui lòng phản hồi lại email này để xác nhận sự có mặt của bạn.</p>
                                    <p>Chúc bạn có một buổi phỏng vấn đạt kết quả tốt nhất!</p>
                                    <p style='margin-top:24px;border-top:1px solid #e2e8f0;padding-top:12px;font-size:13px;color:#64748b;'>
                                        Trân trọng,<br/>
                                        <b>Đội ngũ Tuyển dụng {company?.CompanyName}</b>
                                    </p>
                                </div>";

                            await _emailService.SendEmailAsync(candidateUser.Email, subject, body);
                        }
                        else if (normalizedStatus == "OFFERED")
                        {
                            var subject = $"[Thư mời nhận việc / Offer] Vị trí {job.Title} - {company?.CompanyName}";
                            var body = $@"
                                <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:620px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                                    <h2 style='color:#0284c7;'>THƯ MỜI NHẬN VIỆC (OFFER)</h2>
                                    <p>Xin chào <b>{candidate.FullName}</b>,</p>
                                    <p>Chúc mừng bạn đã vượt qua các vòng đánh giá tại <b>{company?.CompanyName}</b> cho vị trí <b style='color:#0369a1;'>{job.Title}</b>.</p>
                                    {(string.IsNullOrWhiteSpace(dto.Note) ? "" : $"<div style='background-color:#f0f9ff;border-left:4px solid #0284c7;padding:16px;margin:20px 0;border-radius:0 8px 8px 0;'><p style='margin:0;'>📝 <b>Chi tiết Offer:</b> {dto.Note}</p></div>")}
                                    <p>Vui lòng phản hồi email này để xác nhận nhận việc và lịch onboard.</p>
                                    <p style='margin-top:24px;border-top:1px solid #e2e8f0;padding-top:12px;font-size:13px;color:#64748b;'>Trân trọng,<br/><b>Đội ngũ Tuyển dụng {company?.CompanyName}</b></p>
                                </div>";
                            await _emailService.SendEmailAsync(candidateUser.Email, subject, body);
                        }
                        else if (normalizedStatus == "HIRED")
                        {
                            var subject = $"[Chào mừng gia nhập] Vị trí {job.Title} - {company?.CompanyName}";
                            var body = $@"
                                <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:620px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                                    <h2 style='color:#059669;'>CHÚC MỪNG TRÚNG TUYỂN</h2>
                                    <p>Xin chào <b>{candidate.FullName}</b>,</p>
                                    <p>Chào mừng bạn chính thức trở thành thành viên của <b>{company?.CompanyName}</b> ở vị trí <b>{job.Title}</b>!</p>
                                    {(string.IsNullOrWhiteSpace(dto.Note) ? "" : $"<div style='background-color:#ecfdf5;border-left:4px solid #059669;padding:16px;margin:20px 0;border-radius:0 8px 8px 0;'><p style='margin:0;'>📝 <b>Ghi chú Onboard:</b> {dto.Note}</p></div>")}
                                    <p style='margin-top:24px;border-top:1px solid #e2e8f0;padding-top:12px;font-size:13px;color:#64748b;'>Trân trọng,<br/><b>Đội ngũ Tuyển dụng {company?.CompanyName}</b></p>
                                </div>";
                            await _emailService.SendEmailAsync(candidateUser.Email, subject, body);
                        }
                        else if (normalizedStatus == "REJECTED")
                        {
                            var subject = $"[Thông báo kết quả ứng tuyển] Vị trí {job.Title} - {company?.CompanyName}";
                            var body = $@"
                                <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:620px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                                    <h2 style='color:#334155;'>THÔNG BÁO KẾT QUẢ ỨNG TUYỂN</h2>
                                    <p>Kính gửi <b>{candidate.FullName}</b>,</p>
                                    <p>Lời đầu tiên, <b>{company?.CompanyName}</b> xin chân thành cảm ơn bạn đã dành thời gian quan tâm và nộp hồ sơ ứng tuyển vị trí: <b>{job.Title}</b>.</p>
                                    <p>Chúng tôi đánh giá cao kỹ năng và sự chuẩn bị nghiêm túc trong hồ sơ của bạn. Tuy nhiên, ở thời điểm hiện tại, chúng tôi nhận thấy hồ sơ của bạn chưa hoàn toàn trùng khớp với các tiêu chí ưu tiên cho vị trí này.</p>
                                    
                                    <div style='background-color:#f8fafc;border-left:4px solid #94a3b8;padding:16px;margin:20px 0;border-radius:0 8px 8px 0;'>
                                        <p style='margin:0;color:#475569;'>Thông tin hồ sơ của bạn đã được lưu trữ trong cơ sở dữ liệu nhân tài của công ty. Chúng tôi sẽ chủ động liên hệ lại khi có cơ hội việc làm mới phù hợp hơn với bạn trong tương lai.</p>
                                    </div>
                                    
                                    <p>Chúc bạn luôn gặt hái được nhiều thành công và sớm tìm được công việc phù hợp trên con đường sự nghiệp!</p>
                                    <p style='margin-top:24px;border-top:1px solid #e2e8f0;padding-top:12px;font-size:13px;color:#64748b;'>
                                        Trân trọng,<br/>
                                        <b>Ban Tuyển dụng {company?.CompanyName}</b>
                                    </p>
                                </div>";

                            await _emailService.SendEmailAsync(candidateUser.Email, subject, body);
                        }
                    }
                    catch
                    {
                        // Non-blocking email dispatch failure
                    }
                }
            }

            var statusName = normalizedStatus switch
            {
                "INTERVIEW" => "Mời phỏng vấn (Đã gửi email)",
                "REJECTED" => "Từ chối hồ sơ (Đã gửi email)",
                _ => "Đã xem"
            };

            return new ServiceResultDto
            {
                Success = true,
                Message = $"Đã cập nhật trạng thái ứng viên thành: {statusName}."
            };
        }

        public async Task<List<CandidateApplicationHistoryDto>> GetCandidateApplicationsAsync(int candidateUserId)
        {
            var candidate = _unitOfWork.Candidates.GetAll()
                .FirstOrDefault(c => c.UserId == candidateUserId && !c.IsDeleted);

            if (candidate == null)
            {
                return new List<CandidateApplicationHistoryDto>();
            }

            var applications = _unitOfWork.Applications.GetAll()
                .Where(a => a.CandidateId == candidate.Id && !a.IsDeleted)
                .OrderByDescending(a => a.AppliedAt)
                .ToList();

            var jobIds = applications.Select(a => a.JobId).Distinct().ToList();
            var jobs = _unitOfWork.Jobs.GetAll()
                .Where(j => jobIds.Contains(j.Id))
                .ToDictionary(j => j.Id);

            var companyIds = jobs.Values.Select(j => j.CompanyId).Distinct().ToList();
            var companies = _unitOfWork.Companies.GetAll()
                .Where(c => companyIds.Contains(c.Id))
                .ToDictionary(c => c.Id);

            var result = new List<CandidateApplicationHistoryDto>();

            foreach (var a in applications)
            {
                jobs.TryGetValue(a.JobId, out var job);
                Company comp = null;
                if (job != null) companies.TryGetValue(job.CompanyId, out comp);

                result.Add(new CandidateApplicationHistoryDto
                {
                    ApplicationId = a.Id,
                    JobId = a.JobId,
                    JobTitle = job?.Title ?? "Vị trí tuyển dụng",
                    CompanyName = comp?.CompanyName ?? "Doanh nghiệp",
                    CompanyLogoUrl = comp?.LogoUrl ?? "/images/default-company.png",
                    Status = a.Status,
                    EmployerNote = a.EmployerNote,
                    AppliedAt = a.AppliedAt,
                    UpdatedAt = a.UpdatedAt
                });
            }

            return result;
        }

        public Task<CandidateInterviewInvitationDto> GetCandidateInterviewInvitationAsync(int applicationId, int candidateUserId)
        {
            var candidate = _unitOfWork.Candidates.Find(c => c.UserId == candidateUserId && !c.IsDeleted)
                .FirstOrDefault();
            if (candidate == null) return Task.FromResult<CandidateInterviewInvitationDto>(null);

            var application = _unitOfWork.Applications.Find(a =>
                    a.Id == applicationId && a.CandidateId == candidate.Id && !a.IsDeleted)
                .FirstOrDefault();
            if (application == null || !string.Equals(application.Status, "INTERVIEW", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult<CandidateInterviewInvitationDto>(null);
            }

            var interviewHistory = _unitOfWork.ApplicationHistories.Find(history =>
                    history.ApplicationId == application.Id && history.NewStatus == "INTERVIEW")
                .OrderByDescending(history => history.CreatedAt)
                .FirstOrDefault();
            var job = _unitOfWork.Jobs.GetById(application.JobId);
            if (job == null) return Task.FromResult<CandidateInterviewInvitationDto>(null);

            var company = _unitOfWork.Companies.GetById(job.CompanyId);
            var invitationNote = interviewHistory?.Note ?? application.EmployerNote ?? string.Empty;
            var details = InterviewInvitationParser.Parse(invitationNote);

            return Task.FromResult(new CandidateInterviewInvitationDto
            {
                ApplicationId = application.Id,
                JobId = job.Id,
                JobTitle = job.Title,
                CompanyName = company?.CompanyName ?? "Doanh nghiệp",
                InterviewType = details.InterviewType,
                InterviewTime = details.InterviewTime,
                InterviewLocation = details.InterviewLocation,
                Note = details.Note,
                InvitedAt = interviewHistory?.CreatedAt ?? application.UpdatedAt
            });
        }

        public async Task<ServiceResultDto> ToggleSaveJobAsync(int jobId, int candidateUserId)
        {
            var candidate = _unitOfWork.Candidates.GetAll()
                .FirstOrDefault(c => c.UserId == candidateUserId && !c.IsDeleted);

            if (candidate == null)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ ứng viên." };
            }

            var existingSaved = _unitOfWork.SavedJobs.GetAll()
                .FirstOrDefault(s => s.CandidateId == candidate.Id && s.JobId == jobId);

            if (existingSaved != null)
            {
                _unitOfWork.SavedJobs.Remove(existingSaved);
                _unitOfWork.Complete();
                return new ServiceResultDto { Success = true, Message = "Đã bỏ lưu tin tuyển dụng.", Data = false };
            }
            else
            {
                var newSaved = new SavedJob
                {
                    CandidateId = candidate.Id,
                    JobId = jobId,
                    CreatedAt = DateTime.Now
                };
                _unitOfWork.SavedJobs.Add(newSaved);
                _unitOfWork.Complete();
                return new ServiceResultDto { Success = true, Message = "Đã lưu tin tuyển dụng thành công!", Data = true };
            }
        }

        public DateTime? GetApplicationInterviewTime(int applicationId)
        {
            var application = _unitOfWork.Applications.GetById(applicationId);
            if (application == null) return null;

            var interviewHistory = _unitOfWork.ApplicationHistories.GetAll()
                .Where(h => h.ApplicationId == applicationId && string.Equals(h.NewStatus, "INTERVIEW", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(h => h.CreatedAt)
                .FirstOrDefault();

            var parsed = InterviewInvitationParser.Parse(interviewHistory?.Note ?? application.EmployerNote);
            if (!string.IsNullOrWhiteSpace(parsed.InterviewTime) && TryParseInterviewTime(parsed.InterviewTime, out var dt))
            {
                return dt;
            }
            return null;
        }

        public async Task<ServiceResultDto> RespondToOfferAsync(int applicationId, int candidateUserId, bool accept, string note = null)
        {
            var candidate = _unitOfWork.Candidates.GetAll()
                .FirstOrDefault(c => c.UserId == candidateUserId && !c.IsDeleted);
            if (candidate == null)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ ứng viên." };
            }

            var application = _unitOfWork.Applications.GetById(applicationId);
            if (application == null || application.IsDeleted || application.CandidateId != candidate.Id)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy đơn ứng tuyển của bạn." };
            }

            if (!string.Equals(application.Status, "OFFERED", StringComparison.OrdinalIgnoreCase))
            {
                return new ServiceResultDto { Success = false, Message = "Đơn ứng tuyển này hiện không ở trạng thái Offer đang chờ." };
            }

            var newStatus = accept ? "HIRED" : "REJECTED";
            var actionNote = accept
                ? (string.IsNullOrWhiteSpace(note) ? "Ứng viên đã đồng ý nhận Offer (Hoàn thành)." : $"Ứng viên đồng ý Offer: {note.Trim()}")
                : (string.IsNullOrWhiteSpace(note) ? "Ứng viên không đồng ý Offer." : $"Ứng viên từ chối Offer: {note.Trim()}");

            application.Status = newStatus;
            application.EmployerNote = actionNote;
            application.UpdatedAt = DateTime.Now;
            _unitOfWork.Applications.Update(application);

            _unitOfWork.ApplicationHistories.Add(new ApplicationHistory
            {
                ApplicationId = application.Id,
                OldStatus = "OFFERED",
                NewStatus = newStatus,
                Note = actionNote,
                CreatedAt = DateTime.Now
            });

            var latestOffer = _unitOfWork.JobOffers.GetAll()
                .Where(o => o.ApplicationId == application.Id && o.Status == "PENDING")
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();
            if (latestOffer != null)
            {
                latestOffer.Status = accept ? "ACCEPTED" : "REJECTED";
                latestOffer.RespondedAt = DateTime.Now;
                latestOffer.CandidateResponseNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
                _unitOfWork.JobOffers.Update(latestOffer);
            }

            _unitOfWork.Complete();

            var job = _unitOfWork.Jobs.GetById(application.JobId);
            if (_notificationService != null && job != null)
            {
                var members = _unitOfWork.CompanyMembers.GetAll().Where(m => m.CompanyId == job.CompanyId).ToList();
                foreach (var m in members)
                {
                    await _notificationService.CreateUserNotificationAsync(
                        m.UserId,
                        accept ? "Ứng viên đã đồng ý Offer!" : "Ứng viên đã từ chối Offer",
                        $"{candidate.FullName} đã {(accept ? "đồng ý nhận việc" : "từ chối Offer")} cho vị trí {job.Title}.",
                        $"/Employer/Application/CandidateDetail/{application.Id}");
                }
            }

            return new ServiceResultDto
            {
                Success = true,
                Message = accept ? "Chúc mừng! Bạn đã xác nhận đồng ý Offer (Hoàn thành quy trình)." : "Đã ghi nhận bạn từ chối Offer."
            };
        }

        private static string GetWorkModeLabel(string mode) => (mode ?? "").ToUpperInvariant() switch
        {
            "REMOTE" => "Làm việc từ xa (Online / Remote)",
            "HYBRID" => "Kết hợp (Hybrid: Online & Văn phòng)",
            _ => "Làm việc trực tiếp (Onsite)"
        };

        private static string GetEmploymentTypeLabel(string type) => (type ?? "").ToUpperInvariant() switch
        {
            "PROBATION" => "Thử việc",
            "INTERN" => "Thực tập sinh",
            "PART_TIME" => "Bán thời gian / Cộng tác viên",
            _ => "Nhân viên chính thức"
        };

        private static JobOfferDetailDto MapOfferDto(JobOffer o) => new JobOfferDetailDto
        {
            Id = o.Id,
            ApplicationId = o.ApplicationId,
            SalaryText = o.SalaryText,
            SalaryType = o.SalaryType,
            WorkingDaysPerWeek = o.WorkingDaysPerWeek,
            WorkingHours = o.WorkingHours,
            WorkMode = o.WorkMode,
            WorkModeLabel = GetWorkModeLabel(o.WorkMode),
            WorkLocation = o.WorkLocation,
            Department = o.Department,
            EmploymentType = o.EmploymentType,
            EmploymentTypeLabel = GetEmploymentTypeLabel(o.EmploymentType),
            ProbationDuration = o.ProbationDuration,
            ContractDuration = o.ContractDuration,
            ReportingManager = o.ReportingManager,
            StartDate = o.StartDate,
            ExpiresAt = o.ExpiresAt,
            Benefits = o.Benefits,
            AdditionalNote = o.AdditionalNote,
            AttachmentUrl = o.AttachmentUrl,
            AttachmentName = o.AttachmentName,
            Status = o.Status,
            CandidateResponseNote = o.CandidateResponseNote,
            CreatedAt = o.CreatedAt,
            RespondedAt = o.RespondedAt
        };

        public Task<JobOfferDetailDto> GetLatestOfferForApplicationAsync(int applicationId)
        {
            var offer = _unitOfWork.JobOffers.GetAll()
                .Where(o => o.ApplicationId == applicationId)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();
            return Task.FromResult(offer == null ? null : MapOfferDto(offer));
        }

        public Dictionary<int, JobOfferDetailDto> GetLatestOffersByApplicationIds(IEnumerable<int> applicationIds)
        {
            var ids = applicationIds?.Distinct().ToHashSet() ?? new HashSet<int>();
            if (!ids.Any()) return new Dictionary<int, JobOfferDetailDto>();

            return _unitOfWork.JobOffers.GetAll()
                .Where(o => ids.Contains(o.ApplicationId))
                .ToList()
                .GroupBy(o => o.ApplicationId)
                .ToDictionary(g => g.Key, g => MapOfferDto(g.OrderByDescending(x => x.CreatedAt).First()));
        }

        private ServiceResultDto ValidateOfferEligibility(Application application)
        {
            if (!string.Equals(application.Status, "INTERVIEW", StringComparison.OrdinalIgnoreCase))
            {
                return new ServiceResultDto { Success = false, Message = "Chỉ có thể gửi Offer khi hồ sơ đang ở trạng thái Hẹn phỏng vấn." };
            }
            var interviewAt = GetApplicationInterviewTime(application.Id);
            if (interviewAt.HasValue && DateTime.Now < interviewAt.Value)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = $"Chỉ có thể gửi Offer sau ngày giờ phỏng vấn ({interviewAt.Value:dd/MM/yyyy HH:mm})."
                };
            }
            return null;
        }

        public async Task<ServiceResultDto> SendStructuredOfferAsync(SendOfferDto dto, int companyId, int userId)
        {
            if (dto == null || dto.ApplicationId <= 0)
                return new ServiceResultDto { Success = false, Message = "Dữ liệu Offer không hợp lệ." };

            var application = _unitOfWork.Applications.GetById(dto.ApplicationId);
            if (application == null || application.IsDeleted)
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ ứng tuyển." };

            var job = _unitOfWork.Jobs.GetById(application.JobId);
            if (job == null || job.CompanyId != companyId)
                return new ServiceResultDto { Success = false, Message = "Bạn không có quyền thao tác trên hồ sơ này." };

            var offerGate = ValidateOfferEligibility(application);
            if (offerGate != null) return offerGate;

            if (string.IsNullOrWhiteSpace(dto.SalaryText))
                return new ServiceResultDto { Success = false, Message = "Vui lòng nhập mức lương đề xuất." };
            if (string.IsNullOrWhiteSpace(dto.Department))
                return new ServiceResultDto { Success = false, Message = "Vui lòng nhập phòng ban làm việc." };
            if (dto.StartDate == default)
                return new ServiceResultDto { Success = false, Message = "Vui lòng chọn ngày bắt đầu làm việc dự kiến." };

            var empType = (dto.EmploymentType ?? "OFFICIAL").Trim().ToUpperInvariant();
            if (empType != "OFFICIAL" && empType != "PROBATION" && empType != "INTERN" && empType != "PART_TIME")
                empType = "OFFICIAL";

            var workMode = (dto.WorkMode ?? "ONSITE").Trim().ToUpperInvariant();
            if (workMode != "ONSITE" && workMode != "REMOTE" && workMode != "HYBRID")
                workMode = "ONSITE";

            var salaryType = string.Equals(dto.SalaryType, "NET", StringComparison.OrdinalIgnoreCase) ? "NET" : "GROSS";
            int daysPerWeek = Math.Max(1, Math.Min(7, dto.WorkingDaysPerWeek <= 0 ? 5 : dto.WorkingDaysPerWeek));

            string probation = empType == "OFFICIAL"
                ? null
                : (string.IsNullOrWhiteSpace(dto.ProbationDuration) ? null : dto.ProbationDuration.Trim());

            var offer = new JobOffer
            {
                ApplicationId = application.Id,
                CompanyId = companyId,
                CreatedByUserId = userId,
                SalaryText = dto.SalaryText.Trim(),
                SalaryType = salaryType,
                WorkingDaysPerWeek = daysPerWeek,
                WorkingHours = string.IsNullOrWhiteSpace(dto.WorkingHours) ? null : dto.WorkingHours.Trim(),
                WorkMode = workMode,
                WorkLocation = string.IsNullOrWhiteSpace(dto.WorkLocation) ? null : dto.WorkLocation.Trim(),
                Department = dto.Department.Trim(),
                EmploymentType = empType,
                ProbationDuration = probation,
                ContractDuration = string.IsNullOrWhiteSpace(dto.ContractDuration) ? null : dto.ContractDuration.Trim(),
                ReportingManager = string.IsNullOrWhiteSpace(dto.ReportingManager) ? null : dto.ReportingManager.Trim(),
                StartDate = dto.StartDate,
                ExpiresAt = dto.ExpiresAt,
                Benefits = string.IsNullOrWhiteSpace(dto.Benefits) ? null : dto.Benefits.Trim(),
                AdditionalNote = string.IsNullOrWhiteSpace(dto.AdditionalNote) ? null : dto.AdditionalNote.Trim(),
                AttachmentUrl = dto.AttachmentUrl,
                AttachmentName = dto.AttachmentName,
                Status = "PENDING",
                CreatedAt = DateTime.Now
            };
            _unitOfWork.JobOffers.Add(offer);

            var empLabel = GetEmploymentTypeLabel(empType);
            var modeLabel = GetWorkModeLabel(workMode);
            var summary = $"Lương: {offer.SalaryText} ({offer.SalaryType}) • {empLabel} • Phòng: {offer.Department} • {offer.WorkingDaysPerWeek} ngày/tuần • {modeLabel} • Bắt đầu: {offer.StartDate:dd/MM/yyyy}";

            application.Status = "OFFERED";
            application.EmployerNote = summary;
            application.UpdatedAt = DateTime.Now;
            _unitOfWork.Applications.Update(application);

            _unitOfWork.ApplicationHistories.Add(new ApplicationHistory
            {
                ApplicationId = application.Id,
                OldStatus = "INTERVIEW",
                NewStatus = "OFFERED",
                Note = summary,
                CreatedAt = DateTime.Now
            });

            var candidate = _unitOfWork.Candidates.GetById(application.CandidateId);
            var candidateUser = candidate != null ? _unitOfWork.Users.GetById(candidate.UserId) : null;
            var company = _unitOfWork.Companies.GetById(companyId);

            if (_notificationService != null && candidate != null)
            {
                await _notificationService.CreateUserNotificationAsync(
                    candidate.UserId,
                    "Bạn nhận được Thư mời nhận việc (Offer)!",
                    $"{company?.CompanyName} đã gửi Offer cho vị trí {job.Title}. Mức lương: {offer.SalaryText} ({offer.SalaryType}). Vui lòng phản hồi!",
                    "/Candidate/Dashboard/AppliedJobs");
            }

            _unitOfWork.Complete();

            if (dto.SendEmail && candidateUser != null && !string.IsNullOrWhiteSpace(candidateUser.Email))
            {
                try
                {
                    var subject = $"[Thư mời nhận việc / Offer] Vị trí {job.Title} - {company?.CompanyName}";
                    var body = $@"
                        <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:640px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                            <h2 style='color:#0284c7;'>THƯ MỜI NHẬN VIỆC (OFFICIAL OFFER)</h2>
                            <p>Xin chào <b>{candidate.FullName}</b>,</p>
                            <p><b>{company?.CompanyName}</b> trân trọng gửi đến bạn thư mời nhận việc cho vị trí <b style='color:#0369a1;'>{job.Title}</b> với các điều kiện chi tiết sau:</p>
                            <div style='background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:16px;margin:16px 0;'>
                                <p style='margin:4px 0;'><b>• Mức lương:</b> {offer.SalaryText} ({offer.SalaryType})</p>
                                <p style='margin:4px 0;'><b>• Vị trí / Chức vụ:</b> {empLabel}</p>
                                {(string.IsNullOrWhiteSpace(offer.ProbationDuration) ? "" : $"<p style='margin:4px 0;'><b>• Thời gian thử việc/thực tập:</b> {offer.ProbationDuration}</p>")}
                                {(string.IsNullOrWhiteSpace(offer.ContractDuration) ? "" : $"<p style='margin:4px 0;'><b>• Thời hạn hợp đồng:</b> {offer.ContractDuration}</p>")}
                                <p style='margin:4px 0;'><b>• Phòng ban:</b> {offer.Department}</p>
                                {(string.IsNullOrWhiteSpace(offer.ReportingManager) ? "" : $"<p style='margin:4px 0;'><b>• Người quản lý trực tiếp:</b> {offer.ReportingManager}</p>")}
                                <p style='margin:4px 0;'><b>• Thời gian làm việc:</b> {offer.WorkingDaysPerWeek} ngày/tuần {(string.IsNullOrWhiteSpace(offer.WorkingHours) ? "" : $"({offer.WorkingHours})")}</p>
                                <p style='margin:4px 0;'><b>• Hình thức &amp; Địa điểm:</b> {modeLabel}{(string.IsNullOrWhiteSpace(offer.WorkLocation) ? "" : $" — {offer.WorkLocation}")}</p>
                                <p style='margin:4px 0;'><b>• Ngày bắt đầu dự kiến:</b> {offer.StartDate:dd/MM/yyyy}</p>
                                {(offer.ExpiresAt.HasValue ? $"<p style='margin:4px 0;'><b>• Hạn phản hồi Offer:</b> {offer.ExpiresAt.Value:dd/MM/yyyy}</p>" : "")}
                            </div>
                            <p>Vui lòng đăng nhập hệ thống NexusTalent (mục <b>Việc làm đã ứng tuyển</b>) để xác nhận Đồng ý hoặc Từ chối Offer này.</p>
                        </div>";
                    await _emailService.SendEmailAsync(candidateUser.Email, subject, body);
                }
                catch { }
            }

            return new ServiceResultDto { Success = true, Message = "Đã gửi Thư mời nhận việc (Offer) chi tiết đến ứng viên thành công!" };
        }
    }
}
