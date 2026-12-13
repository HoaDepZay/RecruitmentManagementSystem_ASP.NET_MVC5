using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Interfaces;
using RMS.Core.Entities;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Cryptography;
using System.Security.Claims;
using BCrypt.Net;

namespace RMS.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;

        public AuthService(IUnitOfWork unitOfWork, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(inputPassword)) return false;
            try
            {
                if (storedHash.StartsWith("$2") && BCrypt.Net.BCrypt.Verify(inputPassword, storedHash))
                    return true;
            }
            catch { }
            return storedHash == inputPassword;
        }

        private bool ValidatePasswordComplexity(string password, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                errorMessage = "Mật khẩu phải có tối thiểu 6 ký tự.";
                return false;
            }

            if (!password.Any(char.IsUpper))
            {
                errorMessage = "Mật khẩu phải chứa ít nhất 1 ký tự viết hoa (A-Z).";
                return false;
            }

            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                errorMessage = "Mật khẩu phải chứa ít nhất 1 ký tự đặc biệt (ví dụ: !@#$%^&*...).";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto dto)
        {
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email.ToLower() == dto.Email.Trim().ToLower() && !u.IsDeleted);
            if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
            {
                return new AuthResultDto { Success = false, Message = "Email hoặc mật khẩu không chính xác." };
            }

            // Tự động nâng cấp hash sang BCrypt nếu mật khẩu cũ đang lưu dạng plain text
            if (!user.PasswordHash.StartsWith("$2"))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
                _unitOfWork.Users.Update(user);
                _unitOfWork.Complete();
            }

            // Kiểm tra xác thực email
            if (!user.IsEmailVerified)
            {
                return new AuthResultDto 
                { 
                    Success = false, 
                    Message = "Tài khoản của bạn chưa xác thực email. Vui lòng hoàn tất bước xác thực OTP khi đăng ký." 
                };
            }

            if (user.Status != "ACTIVE")
            {
                return new AuthResultDto { Success = false, Message = "Tài khoản của bạn đang bị khóa hoặc chưa kích hoạt." };
            }

            var employerCheck = ValidateEmployerApproval(user);
            if (!employerCheck.Allowed)
            {
                return new AuthResultDto { Success = false, Message = employerCheck.Message };
            }

            var jti = Guid.NewGuid().ToString();
            var accessToken = GenerateAccessToken(user, jti);
            var refreshToken = GenerateRefreshToken();

            var userRefreshToken = new UserRefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                JwtId = jti,
                ExpiredAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.UserRefreshTokens.Add(userRefreshToken);
            _unitOfWork.Complete();

            return new AuthResultDto
            {
                Success = true,
                Message = "Đăng nhập thành công.",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                RequireOtp = false,
                UserInfo = new { user.Id, user.Email, user.Role }
            };
        }

        public Task<AuthResultDto> LoginWithGoogleAsync(string email, string fullName, string avatarUrl, string userAgent, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Task.FromResult(new AuthResultDto
                {
                    Success = false,
                    Message = "Không thể lấy địa chỉ email từ tài khoản Google của bạn."
                });
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            // Truy vấn cả tài khoản IsDeleted để tránh cố tạo mới trùng email vi phạm UNIQUE constraint
            var user = _unitOfWork.Users.GetAll()
                .FirstOrDefault(u => u.Email != null && u.Email.ToLower() == normalizedEmail);

            if (user == null)
            {
                // UC1: Email chưa có trong hệ thống -> mặc định tạo tài khoản Ứng viên (CANDIDATE)
                var randomSecret = Guid.NewGuid().ToString("N") + "Gg!9";
                user = new User
                {
                    Email = normalizedEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(randomSecret),
                    Role = "CANDIDATE",
                    IsEmailVerified = true,
                    Status = "ACTIVE",
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _unitOfWork.Users.Add(user);
                _unitOfWork.Complete();

                var candidate = new Candidate
                {
                    UserId = user.Id,
                    FullName = string.IsNullOrWhiteSpace(fullName) ? normalizedEmail.Split('@')[0] : fullName.Trim(),
                    AvatarUrl = string.IsNullOrWhiteSpace(avatarUrl) ? null : avatarUrl.Trim(),
                    JobSearchStatus = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _unitOfWork.Candidates.Add(candidate);
                _unitOfWork.Complete();
            }
            else
            {
                // UC5a: Tài khoản đã bị xóa mềm khỏi hệ thống
                if (user.IsDeleted)
                {
                    return Task.FromResult(new AuthResultDto
                    {
                        Success = false,
                        Message = "Tài khoản gắn với email này đã bị xóa hoặc vô hiệu hóa khỏi hệ thống."
                    });
                }

                // UC4: Tài khoản ADMIN gốc (không phải nhân sự nội bộ) không được đăng nhập Google.
                // Nhân sự NexusTalent (có hồ sơ Internal_Staff_Profiles đang ACTIVE) được phép đăng nhập nhanh bằng Google.
                if (string.Equals(user.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
                {
                    var staffProfile = _unitOfWork.InternalStaffProfiles.GetAll()
                        .FirstOrDefault(p => p.UserId == user.Id);

                    if (staffProfile == null)
                    {
                        return Task.FromResult(new AuthResultDto
                        {
                            Success = false,
                            Message = "Tài khoản Quản trị viên gốc không được phép đăng nhập qua Google. Vui lòng đăng nhập thủ công bằng Email và Mật khẩu."
                        });
                    }

                    if (!string.Equals(staffProfile.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase))
                    {
                        return Task.FromResult(new AuthResultDto
                        {
                            Success = false,
                            Message = "Tài khoản nhân sự NexusTalent của bạn đang bị tạm khóa. Vui lòng liên hệ Quản trị viên."
                        });
                    }
                }

                // UC5b: Tài khoản bị khóa bởi Admin
                if (string.Equals(user.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase))
                {
                    return Task.FromResult(new AuthResultDto
                    {
                        Success = false,
                        Message = "Tài khoản của bạn đã bị khóa bởi Quản trị viên. Vui lòng liên hệ bộ phận hỗ trợ."
                    });
                }

                // UC3: Kiểm tra trạng thái duyệt Doanh nghiệp trước (kể cả khi user đang INACTIVE do chưa OTP)
                var employerCheck = ValidateEmployerApproval(user);
                if (!employerCheck.Allowed)
                {
                    return Task.FromResult(new AuthResultDto
                    {
                        Success = false,
                        Message = employerCheck.Message
                    });
                }

                bool needUpdate = false;

                // UC5c: Nếu user đang INACTIVE do trước đó đăng ký thường chưa nhập OTP, Google đã xác thực email nên kích hoạt luôn
                if (string.Equals(user.Status, "INACTIVE", StringComparison.OrdinalIgnoreCase))
                {
                    user.Status = "ACTIVE";
                    user.IsEmailVerified = true;
                    user.UpdatedAt = DateTime.Now;
                    _unitOfWork.Users.Update(user);
                    needUpdate = true;
                }
                else if (!string.Equals(user.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase))
                {
                    return Task.FromResult(new AuthResultDto
                    {
                        Success = false,
                        Message = "Tài khoản của bạn đang bị khóa hoặc chưa đủ điều kiện kích hoạt."
                    });
                }
                else if (!user.IsEmailVerified)
                {
                    user.IsEmailVerified = true;
                    user.UpdatedAt = DateTime.Now;
                    _unitOfWork.Users.Update(user);
                    needUpdate = true;
                }

                if (string.Equals(user.Role, "CANDIDATE", StringComparison.OrdinalIgnoreCase))
                {
                    var candidate = _unitOfWork.Candidates.GetAll()
                        .FirstOrDefault(c => c.UserId == user.Id && !c.IsDeleted);
                    if (candidate == null)
                    {
                        _unitOfWork.Candidates.Add(new Candidate
                        {
                            UserId = user.Id,
                            FullName = string.IsNullOrWhiteSpace(fullName) ? normalizedEmail.Split('@')[0] : fullName.Trim(),
                            AvatarUrl = string.IsNullOrWhiteSpace(avatarUrl) ? null : avatarUrl.Trim(),
                            JobSearchStatus = true,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        });
                        needUpdate = true;
                    }
                    else if (string.IsNullOrWhiteSpace(candidate.AvatarUrl) && !string.IsNullOrWhiteSpace(avatarUrl))
                    {
                        candidate.AvatarUrl = avatarUrl.Trim();
                        candidate.UpdatedAt = DateTime.Now;
                        _unitOfWork.Candidates.Update(candidate);
                        needUpdate = true;
                    }
                }

                if (needUpdate)
                {
                    _unitOfWork.Complete();
                }
            }

            var jti = Guid.NewGuid().ToString();
            var accessToken = GenerateAccessToken(user, jti);
            var refreshToken = GenerateRefreshToken();

            _unitOfWork.UserRefreshTokens.Add(new UserRefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                JwtId = jti,
                ExpiredAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow
            });
            _unitOfWork.Complete();

            return Task.FromResult(new AuthResultDto
            {
                Success = true,
                Message = "Đăng nhập bằng Google thành công.",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                RequireOtp = false,
                UserInfo = new { user.Id, user.Email, user.Role }
            });
        }

        public async Task<AuthResultDto> VerifyLoginOtpAsync(VerifyOtpDto dto, string userAgent, string ipAddress)
        {
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email.ToLower() == dto.Email.Trim().ToLower() && !u.IsDeleted);
            if (user == null)
            {
                return new AuthResultDto { Success = false, Message = "Tài khoản không tồn tại." };
            }

            var validOtp = _unitOfWork.UserOtps.GetAll()
                .Where(o => o.UserId == user.Id && o.OtpCode == dto.OtpCode && !o.IsUsed && o.ExpiredAt >= DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();

            if (validOtp == null)
            {
                return new AuthResultDto { Success = false, Message = "Mã OTP không chính xác hoặc đã hết hạn." };
            }

            var employerCheck = ValidateEmployerApproval(user);
            if (!employerCheck.Allowed)
            {
                return new AuthResultDto { Success = false, Message = employerCheck.Message };
            }

            validOtp.IsUsed = true;
            _unitOfWork.UserOtps.Update(validOtp);

            var jti = Guid.NewGuid().ToString();
            var accessToken = GenerateAccessToken(user, jti);
            var refreshToken = GenerateRefreshToken();

            var userRefreshToken = new UserRefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                JwtId = jti,
                ExpiredAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.UserRefreshTokens.Add(userRefreshToken);
            _unitOfWork.Complete();

            return new AuthResultDto
            {
                Success = true,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                UserInfo = new { user.Id, user.Email, user.Role }
            };
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return new AuthResultDto { Success = false, Message = "Email và mật khẩu không được để trống." };
            }

            if (!ValidatePasswordComplexity(dto.Password, out string passwordValidationError))
            {
                return new AuthResultDto { Success = false, Message = passwordValidationError };
            }

            var normalizedEmail = dto.Email.Trim().ToLower();
            var existingUser = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email.ToLower() == normalizedEmail && !u.IsDeleted);

            if (existingUser != null)
            {
                if (existingUser.IsEmailVerified)
                {
                    return new AuthResultDto { Success = false, Message = "Email này đã được sử dụng." };
                }
            }

            var normalizedRole = (dto.Role ?? "CANDIDATE").Trim().ToUpper();
            if (normalizedRole != "CANDIDATE" && normalizedRole != "EMPLOYER" && normalizedRole != "ADMIN")
            {
                normalizedRole = "CANDIDATE";
            }

            // Kiểm tra Blacklist (MST, Email/Domain & SĐT/Zalo)
            if (normalizedRole == "EMPLOYER")
            {
                var activeBlacklists = _unitOfWork.EntityBlacklists.GetAll().Where(b => b.IsActive).ToList();
                if (!string.IsNullOrWhiteSpace(dto.TaxCode))
                {
                    var normTaxCheck = dto.TaxCode.Trim().ToLower();
                    if (activeBlacklists.Any(b => b.EntityType == "TAX_CODE" && !string.IsNullOrWhiteSpace(b.EntityValue) && b.EntityValue.Trim().ToLower() == normTaxCheck))
                    {
                        return new AuthResultDto { Success = false, Message = "Mã số thuế này đã bị đưa vào Danh sách đen (Blacklist) do vi phạm nghiêm trọng quy chế sàn." };
                    }
                }
                if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email.Contains('@'))
                {
                    var normEmail = dto.Email.Trim().ToLower();
                    var domain = normEmail.Split('@').Last().Trim().ToLower();
                    var publicDomains = new[] { "gmail.com", "yahoo.com", "outlook.com", "hotmail.com", "icloud.com" };
                    var emailBlacklisted = activeBlacklists.Any(b =>
                    {
                        if (string.IsNullOrWhiteSpace(b.EntityValue)) return false;
                        var val = b.EntityValue.Trim().ToLower();
                        if (b.EntityType == "EMAIL" || (b.EntityType == "EMAIL_DOMAIN" && val.Contains("@")))
                            return val == normEmail;
                        if (b.EntityType == "EMAIL_DOMAIN")
                            return !publicDomains.Contains(domain) && val == domain;
                        return false;
                    });
                    if (emailBlacklisted)
                    {
                        return new AuthResultDto { Success = false, Message = $"Email hoặc tên miền '{domain}' nằm trong Danh sách đen (Blacklist) và không được phép đăng ký mới." };
                    }
                }
                if (!string.IsNullOrWhiteSpace(dto.Phone))
                {
                    var normPhone = dto.Phone.Trim().ToLower();
                    var digitsPhone = new string(normPhone.Where(char.IsDigit).ToArray());
                    var phoneBlacklisted = activeBlacklists.Any(b =>
                    {
                        if (b.EntityType != "PHONE_ZALO" || string.IsNullOrWhiteSpace(b.EntityValue)) return false;
                        var val = b.EntityValue.Trim().ToLower();
                        var valDigits = new string(val.Where(char.IsDigit).ToArray());
                        return val == normPhone || (!string.IsNullOrEmpty(digitsPhone) && valDigits == digitsPhone);
                    });
                    if (phoneBlacklisted)
                    {
                        return new AuthResultDto { Success = false, Message = "Số điện thoại này nằm trong Danh sách đen (Blacklist) và không được phép đăng ký mới." };
                    }
                }
            }

            // Giải pháp 5: Chặn trùng Mã số thuế đã APPROVED hoặc BLOCKED ngay lúc đăng ký Employer
            if (normalizedRole == "EMPLOYER" && !string.IsNullOrWhiteSpace(dto.TaxCode))
            {
                var normalizedTax = dto.TaxCode.Trim().ToLower();
                var existingCompany = _unitOfWork.Companies.GetAll()
                    .FirstOrDefault(c => !c.IsDeleted && c.TaxCode != null && c.TaxCode.Trim().ToLower() == normalizedTax);

                if (existingCompany != null)
                {
                    if (string.Equals(existingCompany.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase))
                    {
                        return new AuthResultDto { Success = false, Message = "Mã số thuế này thuộc về doanh nghiệp đang bị khóa hoạt động trên hệ thống." };
                    }
                    if (string.Equals(existingCompany.Status, "APPROVED", StringComparison.OrdinalIgnoreCase))
                    {
                        return new AuthResultDto { Success = false, Message = "Mã số thuế này đã được đăng ký và phê duyệt trên hệ thống. Vui lòng liên hệ Quản trị viên doanh nghiệp để được mời vào công ty." };
                    }
                }
            }

            // Băm mật khẩu an toàn bằng BCrypt
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            User user;
            if (existingUser != null)
            {
                user = existingUser;
                user.PasswordHash = hashedPassword;
                user.Role = normalizedRole;
                user.UpdatedAt = DateTime.Now;
                _unitOfWork.Users.Update(user);
            }
            else
            {
                user = new User
                {
                    Email = normalizedEmail,
                    PasswordHash = hashedPassword,
                    Role = normalizedRole,
                    IsEmailVerified = false, // Cần xác thực OTP
                    Status = "INACTIVE",     // Chờ xác thực email mới kích hoạt
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _unitOfWork.Users.Add(user);
                _unitOfWork.Complete();

                if (normalizedRole == "CANDIDATE")
                {
                    var candidate = new Candidate
                    {
                        UserId = user.Id,
                        FullName = string.IsNullOrWhiteSpace(dto.FullName) ? normalizedEmail.Split('@')[0] : dto.FullName,
                        Phone = dto.Phone,
                        JobSearchStatus = true,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    _unitOfWork.Candidates.Add(candidate);
                }
                else if (normalizedRole == "EMPLOYER")
                {
                    var company = new Company
                    {
                        CompanyName = string.IsNullOrWhiteSpace(dto.CompanyName) ? "Doanh nghiệp mới" : dto.CompanyName,
                        TaxCode = string.IsNullOrWhiteSpace(dto.TaxCode) ? "TAX-" + Guid.NewGuid().ToString().Substring(0, 8) : dto.TaxCode,
                        Address = string.IsNullOrWhiteSpace(dto.Address) ? "Việt Nam" : dto.Address,
                        Website = dto.Website,
                        Phone = dto.Phone,
                        ContactName = dto.FullName,
                        BusinessLicenseUrl = string.IsNullOrWhiteSpace(dto.BusinessLicenseUrl) ? "/uploads/licenses/pending.pdf" : dto.BusinessLicenseUrl,
                        Status = "PENDING", // Doanh nghiệp cần Admin phê duyệt
                        IsDeleted = false,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    _unitOfWork.Companies.Add(company);
                    _unitOfWork.Complete();

                    var member = new CompanyMember
                    {
                        CompanyId = company.Id,
                        UserId = user.Id,
                        CompanyRole = "ADMIN",
                        JoinedAt = DateTime.Now
                    };
                    _unitOfWork.CompanyMembers.Add(member);
                }
            }

            // Sinh mã OTP xác thực email (hạn 10 phút)
            var otp = new Random().Next(100000, 999999).ToString();
            var userOtp = new UserOtp
            {
                UserId = user.Id,
                OtpCode = otp,
                OtpType = "VERIFY_EMAIL",
                ExpiredAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };
            _unitOfWork.UserOtps.Add(userOtp);
            _unitOfWork.Complete();

            // Gửi email OTP đăng ký
            var roleTitle = normalizedRole == "EMPLOYER" ? "Nhà tuyển dụng" : "Ứng viên";
            var subject = $"Mã xác thực OTP đăng ký tài khoản {roleTitle} - RMS";
            var body = $@"
                <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:550px;margin:0 auto;padding:20px;border:1px solid #e5e7eb;rounded:12px;'>
                    <h2 style='color:#2563eb;'>Chào mừng bạn gia nhập hệ thống RMS!</h2>
                    <p>Bạn đang đăng ký tài khoản vai trò: <b>{roleTitle}</b> với email: <b>{user.Email}</b>.</p>
                    <p>Mã xác thực OTP của bạn là:</p>
                    <div style='background-color:#eff6ff;padding:15px;text-align:center;font-size:28px;font-weight:bold;letter-spacing:6px;color:#1d4ed8;border-radius:8px;margin:20px 0;'>
                        {otp}
                    </div>
                    <p style='color:#6b7280;font-size:13px;'>Mã OTP này có hiệu lực trong <b>10 phút</b>. Vui lòng nhập mã trên trang đăng ký để hoàn tất kích hoạt tài khoản.</p>
                </div>";

            await _emailService.SendEmailAsync(user.Email, subject, body);

            return new AuthResultDto
            {
                Success = true,
                RequireOtp = true,
                Message = "Mã xác thực OTP đã được gửi đến email của bạn. Vui lòng kiểm tra hộp thư để hoàn tất kích hoạt tài khoản.",
                UserInfo = new { user.Id, user.Email, user.Role }
            };
        }

        public async Task<AuthResultDto> VerifyRegisterOtpAsync(VerifyOtpDto dto)
        {
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email.ToLower() == dto.Email.Trim().ToLower() && !u.IsDeleted);
            if (user == null)
            {
                return new AuthResultDto { Success = false, Message = "Tài khoản không tồn tại." };
            }

            var validOtp = _unitOfWork.UserOtps.GetAll()
                .Where(o => o.UserId == user.Id && o.OtpCode == dto.OtpCode && o.OtpType == "VERIFY_EMAIL" && !o.IsUsed && o.ExpiredAt >= DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();

            if (validOtp == null)
            {
                return new AuthResultDto { Success = false, Message = "Mã OTP không chính xác hoặc đã hết hạn." };
            }

            validOtp.IsUsed = true;
            user.IsEmailVerified = true;
            user.Status = "ACTIVE";
            user.UpdatedAt = DateTime.Now;

            _unitOfWork.UserOtps.Update(validOtp);
            _unitOfWork.Users.Update(user);
            _unitOfWork.Complete();

            return new AuthResultDto
            {
                Success = true,
                Message = user.Role == "EMPLOYER"
                    ? "Xác thực email thành công! Hồ sơ doanh nghiệp đã được gửi đến Admin để phê duyệt. Bạn có thể đăng nhập."
                    : "Xác thực email thành công! Tài khoản đã được kích hoạt, vui lòng đăng nhập.",
                UserInfo = new { user.Id, user.Email, user.Role }
            };
        }

        public async Task<AuthResultDto> RefreshTokenAsync(string refreshToken, string userAgent, string ipAddress)
        {
            if (string.IsNullOrEmpty(refreshToken))
            {
                return new AuthResultDto { Success = false, Message = "Refresh token không hợp lệ." };
            }

            var tokenRecord = _unitOfWork.UserRefreshTokens.GetAll().FirstOrDefault(t => t.Token == refreshToken);
            if (tokenRecord == null || tokenRecord.IsRevoked || tokenRecord.ExpiredAt < DateTime.UtcNow)
            {
                return new AuthResultDto { Success = false, Message = "Phiên đăng nhập đã hết hạn hoặc bị thu hồi." };
            }

            tokenRecord.IsRevoked = true;
            _unitOfWork.UserRefreshTokens.Update(tokenRecord);

            var user = _unitOfWork.Users.GetById(tokenRecord.UserId);
            if (user == null || user.Status != "ACTIVE" || user.IsDeleted)
            {
                return new AuthResultDto { Success = false, Message = "Tài khoản không hợp lệ." };
            }

            var newJti = Guid.NewGuid().ToString();
            var newAccessToken = GenerateAccessToken(user, newJti);
            var newRefreshToken = GenerateRefreshToken();

            var newRefreshTokenRecord = new UserRefreshToken
            {
                UserId = user.Id,
                Token = newRefreshToken,
                JwtId = newJti,
                ExpiredAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.UserRefreshTokens.Add(newRefreshTokenRecord);
            _unitOfWork.Complete();

            return new AuthResultDto
            {
                Success = true,
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                UserInfo = new { user.Id, user.Email, user.Role }
            };
        }

        public AuthResultDto Logout(string refreshToken)
        {
            if (!string.IsNullOrEmpty(refreshToken))
            {
                var tokenRecord = _unitOfWork.UserRefreshTokens.GetAll().FirstOrDefault(t => t.Token == refreshToken);
                if (tokenRecord != null)
                {
                    tokenRecord.IsRevoked = true;
                    _unitOfWork.UserRefreshTokens.Update(tokenRecord);
                    _unitOfWork.Complete();
                }
            }
            return new AuthResultDto { Success = true, Message = "Đăng xuất thành công." };
        }

        public async Task<AuthResultDto> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email.ToLower() == dto.Email.Trim().ToLower() && !u.IsDeleted);
            if (user == null)
            {
                return new AuthResultDto { Success = true, Message = "Nếu email tồn tại trong hệ thống, mã OTP đã được gửi." };
            }

            var otp = new Random().Next(100000, 999999).ToString();
            var userOtp = new UserOtp
            {
                UserId = user.Id,
                OtpCode = otp,
                OtpType = "FORGOT_PASSWORD",
                ExpiredAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.UserOtps.Add(userOtp);
            _unitOfWork.Complete();

            var subject = "Mã xác thực OTP - Khôi phục mật khẩu";
            var body = $"<h3>Mã OTP đặt lại mật khẩu của bạn là: <b style='color:#2563eb;font-size:24px;'>{otp}</b></h3><p>Mã này có hiệu lực trong 5 phút. Vui lòng không chia sẻ cho bất kỳ ai.</p>";

            await _emailService.SendEmailAsync(user.Email, subject, body);

            return new AuthResultDto { Success = true, Message = "Nếu email tồn tại trong hệ thống, mã OTP đã được gửi." };
        }

        public AuthResultDto ResetPassword(ResetPasswordDto dto)
        {
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email.ToLower() == dto.Email.Trim().ToLower() && !u.IsDeleted);
            if (user == null)
            {
                return new AuthResultDto { Success = false, Message = "Mã OTP không hợp lệ hoặc đã hết hạn." };
            }

            var validOtp = _unitOfWork.UserOtps.GetAll()
                .Where(o => o.UserId == user.Id && o.OtpCode == dto.OtpCode && o.OtpType == "FORGOT_PASSWORD" && !o.IsUsed && o.ExpiredAt >= DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();

            if (validOtp == null)
            {
                return new AuthResultDto { Success = false, Message = "Mã OTP không hợp lệ hoặc đã hết hạn." };
            }

            validOtp.IsUsed = true;

            if (!ValidatePasswordComplexity(dto.NewPassword, out string pwdError))
            {
                return new AuthResultDto { Success = false, Message = pwdError };
            }

            // Băm mật khẩu mới bằng BCrypt
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.UpdatedAt = DateTime.Now;

            _unitOfWork.UserOtps.Update(validOtp);
            _unitOfWork.Users.Update(user);
            _unitOfWork.Complete();

            return new AuthResultDto { Success = true, Message = "Mật khẩu đã được đặt lại thành công." };
        }

        public async Task<AuthResultDto> RequestChangePasswordOtpAsync(int userId)
        {
            var user = _unitOfWork.Users.GetById(userId);
            if (user == null || user.IsDeleted) return new AuthResultDto { Success = false, Message = "Tài khoản không tồn tại." };

            var otp = new Random().Next(100000, 999999).ToString();
            var userOtp = new UserOtp
            {
                UserId = user.Id,
                OtpCode = otp,
                OtpType = "VERIFY_EMAIL",
                ExpiredAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.UserOtps.Add(userOtp);
            _unitOfWork.Complete();

            var subject = "Mã xác thực OTP - Đổi mật khẩu";
            var body = $"<h3>Mã OTP để đổi mật khẩu của bạn là: <b style='color:#2563eb;font-size:24px;'>{otp}</b></h3><p>Mã này có hiệu lực trong 5 phút.</p>";

            await _emailService.SendEmailAsync(user.Email, subject, body);

            return new AuthResultDto { Success = true, Message = "OTP đã được gửi đến email của bạn." };
        }

        public AuthResultDto ChangePassword(int userId, ChangePasswordDto dto)
        {
            var user = _unitOfWork.Users.GetById(userId);
            if (user == null || user.IsDeleted) return new AuthResultDto { Success = false, Message = "Tài khoản không tồn tại." };

            if (!VerifyPassword(dto.OldPassword, user.PasswordHash))
                return new AuthResultDto { Success = false, Message = "Mật khẩu cũ không chính xác." };

            var validOtp = _unitOfWork.UserOtps.GetAll()
                .Where(o => o.UserId == user.Id && o.OtpCode == dto.OtpCode && !o.IsUsed && o.ExpiredAt >= DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();

            if (validOtp == null)
                return new AuthResultDto { Success = false, Message = "Mã OTP không hợp lệ hoặc đã hết hạn." };

            validOtp.IsUsed = true;

            if (!ValidatePasswordComplexity(dto.NewPassword, out string pwdError))
            {
                return new AuthResultDto { Success = false, Message = pwdError };
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.UpdatedAt = DateTime.Now;

            _unitOfWork.UserOtps.Update(validOtp);
            _unitOfWork.Users.Update(user);
            _unitOfWork.Complete();

            return new AuthResultDto { Success = true, Message = "Đổi mật khẩu thành công." };
        }

        private string GenerateAccessToken(User user, string jti)
        {
            var secretKey = AppConfigHelper.Get("JwtSettings:SecretKey", "super_secret_key_12345678901234567890");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, jti)
            };

            var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == user.Id);
            var company = membership == null ? null : _unitOfWork.Companies.GetById(membership.CompanyId);
            var hasApprovedEmployerAccess = membership != null && company != null && !company.IsDeleted &&
                string.Equals(company.Status, "APPROVED", StringComparison.OrdinalIgnoreCase);

            if (hasApprovedEmployerAccess)
            {
                if (string.Equals(user.Role, "CANDIDATE", StringComparison.OrdinalIgnoreCase))
                {
                    claims.Add(new Claim(ClaimTypes.Role, "EMPLOYER"));
                }

                claims.Add(new Claim("CompanyId", membership.CompanyId.ToString()));
                claims.Add(new Claim("CompanyRole", membership.CompanyRole));
            }

            var token = new JwtSecurityToken(
                issuer: AppConfigHelper.Get("JwtSettings:Issuer", "NexusTalent"),
                audience: AppConfigHelper.Get("JwtSettings:Audience", "NexusTalent"),
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private (bool Allowed, string Message) ValidateEmployerApproval(User user)
        {
            if (!string.Equals(user.Role, "EMPLOYER", StringComparison.OrdinalIgnoreCase))
            {
                return (true, null);
            }

            var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(cm => cm.UserId == user.Id);
            if (member == null)
            {
                return (false, "Không tìm thấy thông tin Doanh nghiệp liên kết với tài khoản này.");
            }

            var company = _unitOfWork.Companies.GetById(member.CompanyId);
            if (company == null || company.IsDeleted)
            {
                return (false, "Hồ sơ Doanh nghiệp không tồn tại hoặc đã bị xóa.");
            }

            if (string.Equals(company.Status, "PENDING", StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Email của bạn đang chờ duyệt để trở thành nhà tuyển dụng với NexusTalent.");
            }

            if (string.Equals(company.Status, "REJECTED", StringComparison.OrdinalIgnoreCase))
            {
                var reason = !string.IsNullOrWhiteSpace(company.RejectionReason) ? $" Lý do: {company.RejectionReason}." : "";
                return (false, $"Hồ sơ đăng ký Doanh nghiệp của bạn đã bị từ chối phê duyệt.{reason} Vui lòng liên hệ ban quản trị để được hỗ trợ.");
            }

            if (string.Equals(company.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Tài khoản Doanh nghiệp của bạn đã bị khóa hoặc tạm dừng hoạt động trên hệ thống.");
            }

            if (!string.Equals(company.Status, "APPROVED", StringComparison.OrdinalIgnoreCase))
            {
                return (false, $"Tài khoản Doanh nghiệp chưa đủ điều kiện đăng nhập (Trạng thái: {company.Status}).");
            }

            return (true, null);
        }
    }
}
