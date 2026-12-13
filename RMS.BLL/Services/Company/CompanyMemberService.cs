using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class CompanyMemberService : ICompanyMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;

        public CompanyMemberService(IUnitOfWork unitOfWork, IEmailService emailService, INotificationService notificationService = null)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _notificationService = notificationService;
        }

        public async Task<List<CompanyMemberDto>> GetCompanyMembersAsync(int companyId, int currentUserId)
        {
            var memberships = _unitOfWork.CompanyMembers.GetAll()
                .Where(m => m.CompanyId == companyId)
                .ToList();

            var userIds = memberships.Select(m => m.UserId).Distinct().ToList();

            var users = _unitOfWork.Users.GetAll()
                .Where(u => userIds.Contains(u.Id) && !u.IsDeleted)
                .ToDictionary(u => u.Id);

            var profiles = _unitOfWork.Candidates.GetAll()
                .Where(c => userIds.Contains(c.UserId) && !c.IsDeleted)
                .ToDictionary(c => c.UserId);

            // Find earliest ADMIN to label as Owner
            var firstAdminId = memberships
                .Where(m => m.CompanyRole == "ADMIN")
                .OrderBy(m => m.JoinedAt)
                .Select(m => m.UserId)
                .FirstOrDefault();

            var result = new List<CompanyMemberDto>();

            foreach (var m in memberships)
            {
                if (!users.TryGetValue(m.UserId, out var user))
                    continue;

                profiles.TryGetValue(m.UserId, out var profile);

                result.Add(new CompanyMemberDto
                {
                    UserId = m.UserId,
                    Email = user.Email,
                    FullName = !string.IsNullOrWhiteSpace(profile?.FullName) ? profile.FullName : user.Email.Split('@')[0],
                    Phone = profile?.Phone ?? string.Empty,
                    CompanyRole = m.CompanyRole,
                    Permissions = EmployerPermissionCatalog.ResolvePermissions(m.CompanyRole, m.PermissionsJson),
                    JoinedAt = m.JoinedAt,
                    IsSelf = m.UserId == currentUserId,
                    IsOwner = m.UserId == firstAdminId
                });
            }

            // Order by Role hierarchy: ADMIN (1), HR_MANAGER (2), HR_STAFF (3), then by JoinedAt
            return result
                .OrderBy(m => GetRolePriority(m.CompanyRole))
                .ThenBy(m => m.JoinedAt)
                .ToList();
        }

        public async Task<string> GetUserRoleInCompanyAsync(int companyId, int userId)
        {
            var membership = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == userId);
            return membership?.CompanyRole;
        }

        public async Task<CompanyMemberResultDto> InviteOrAddMemberAsync(int companyId, InviteMemberDto dto, int requesterUserId)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email))
            {
                return new CompanyMemberResultDto { Success = false, Message = "Thông tin mời thành viên không hợp lệ." };
            }

            var company = _unitOfWork.Companies.GetById(companyId);
            if (company == null || company.IsDeleted)
            {
                return new CompanyMemberResultDto { Success = false, Message = "Không tìm thấy thông tin doanh nghiệp." };
            }
            if (!string.Equals(company.Status, "APPROVED", StringComparison.OrdinalIgnoreCase))
            {
                return new CompanyMemberResultDto { Success = false, Message = "Doanh nghiệp chưa được phê duyệt (APPROVED) hoặc đang bị khóa, không thể mời thêm thành viên." };
            }

            // Validate requester permissions
            var requesterMembership = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == requesterUserId);

            if (requesterMembership == null)
            {
                return new CompanyMemberResultDto { Success = false, Message = "Bạn không thuộc tổ chức doanh nghiệp này." };
            }

            var requesterPerms = EmployerPermissionCatalog.ResolvePermissions(requesterMembership.CompanyRole, requesterMembership.PermissionsJson);
            bool canManageMembers = requesterMembership.CompanyRole == "ADMIN" || requesterPerms.Contains("EMP_MEMBER.MANAGE");

            var normalizedRole = (dto.CompanyRole ?? "HR_STAFF").Trim().ToUpper();
            if (normalizedRole != "ADMIN" && normalizedRole != "HR_MANAGER" && normalizedRole != "HR_STAFF")
            {
                return new CompanyMemberResultDto { Success = false, Message = "Vai trò được chọn không hợp lệ." };
            }

            // Role & permission escalation checking: non-ADMIN without EMP_MEMBER.MANAGE can only invite HR_STAFF
            if (!canManageMembers)
            {
                if (requesterMembership.CompanyRole != "HR_MANAGER")
                {
                    return new CompanyMemberResultDto { Success = false, Message = "Bạn không có quyền mời thêm thành viên vào công ty." };
                }
                if (normalizedRole != "HR_STAFF")
                {
                    return new CompanyMemberResultDto
                    {
                        Success = false,
                        Message = "Trưởng nhóm tuyển dụng (HR Manager) chỉ được phép mời nhân sự vai trò Chuyên viên tuyển dụng (HR Staff)."
                    };
                }
                if (dto.Permissions != null && dto.Permissions.Any(p => !EmployerPermissionCatalog.RolePresets["HR_STAFF"].Contains(p, StringComparer.OrdinalIgnoreCase)))
                {
                    return new CompanyMemberResultDto
                    {
                        Success = false,
                        Message = "Bạn không có quyền cấp các quyền vượt quá phạm vi HR Staff."
                    };
                }
            }

            var normalizedEmail = dto.Email.Trim().ToLower();
            var existingUser = _unitOfWork.Users.GetAll()
                .FirstOrDefault(u => u.Email.ToLower() == normalizedEmail && !u.IsDeleted);

            if (existingUser != null)
            {
                if (!string.Equals(existingUser.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase))
                {
                    return new CompanyMemberResultDto { Success = false, Message = "Tài khoản này hiện đang bị khóa hoặc chưa kích hoạt, không thể mời vào doanh nghiệp." };
                }
                if (string.Equals(existingUser.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
                {
                    return new CompanyMemberResultDto { Success = false, Message = "Không thể mời tài khoản Quản trị viên hệ thống (System Admin) làm nhân viên doanh nghiệp." };
                }

                // Check if user already belongs to a company
                var existingMembership = _unitOfWork.CompanyMembers.GetAll()
                    .FirstOrDefault(m => m.UserId == existingUser.Id);

                if (existingMembership != null)
                {
                    if (existingMembership.CompanyId == companyId)
                    {
                        return new CompanyMemberResultDto { Success = false, Message = "Tài khoản email này đã là thành viên trong công ty của bạn." };
                    }
                    var currentCompany = _unitOfWork.Companies.GetById(existingMembership.CompanyId);
                    var currentCompanyName = currentCompany?.CompanyName ?? "công ty khác";
                    if (string.Equals(existingUser.Role, "EMPLOYER", StringComparison.OrdinalIgnoreCase))
                    {
                        return new CompanyMemberResultDto
                        {
                            Success = false,
                            Message = $"Email này là tài khoản Nhà tuyển dụng của {currentCompanyName}. Tài khoản doanh nghiệp không thể được mời làm thành viên của công ty khác."
                        };
                    }

                    return new CompanyMemberResultDto
                    {
                        Success = false,
                        Message = $"Email này đang là thành viên của {currentCompanyName}. Hệ thống chỉ cho phép một công ty trên mỗi tài khoản; thành viên cần rời công ty hiện tại trước khi được mời vào công ty mới."
                    };
                }

                if (string.Equals(existingUser.Role, "EMPLOYER", StringComparison.OrdinalIgnoreCase))
                {
                    return new CompanyMemberResultDto
                    {
                        Success = false,
                        Message = "Email này là tài khoản Nhà tuyển dụng đã đăng ký doanh nghiệp. Không thể mời tài khoản doanh nghiệp vào làm thành viên của công ty khác; hãy mời email của nhân viên hoặc tài khoản ứng viên."
                    };
                }

                if (!string.Equals(existingUser.Role, "CANDIDATE", StringComparison.OrdinalIgnoreCase))
                {
                    return new CompanyMemberResultDto { Success = false, Message = "Loại tài khoản này không thể được mời làm thành viên công ty." };
                }

                // Membership grants Employer capabilities; keep the account's Candidate role and profile.
                // This lets the same person manage their profile and apply for jobs.
                var existingProfile = _unitOfWork.Candidates.GetAll()
                    .FirstOrDefault(c => c.UserId == existingUser.Id);
                if (existingProfile == null)
                {
                    _unitOfWork.Candidates.Add(new Candidate
                    {
                        UserId = existingUser.Id,
                        FullName = string.IsNullOrWhiteSpace(dto.FullName)
                            ? existingUser.Email.Split('@')[0]
                            : dto.FullName.Trim(),
                        Phone = dto.Phone?.Trim(),
                        JobSearchStatus = false,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    });
                }
                else if (existingProfile.IsDeleted)
                {
                    existingProfile.IsDeleted = false;
                    existingProfile.UpdatedAt = DateTime.Now;
                }

                var resolvedPerms = (dto.Permissions != null && dto.Permissions.Any())
                    ? EmployerPermissionCatalog.Expand(null, dto.Permissions)
                    : EmployerPermissionCatalog.ResolvePermissions(normalizedRole, null);
                var newMember = new CompanyMember
                {
                    CompanyId = companyId,
                    UserId = existingUser.Id,
                    CompanyRole = normalizedRole,
                    PermissionsJson = System.Text.Json.JsonSerializer.Serialize(resolvedPerms),
                    JoinedAt = DateTime.Now
                };
                _unitOfWork.CompanyMembers.Add(newMember);
                _unitOfWork.Complete();

                // Send email notification
                var roleName = GetRoleDisplayName(normalizedRole);
                var safeCompany = System.Net.WebUtility.HtmlEncode(company.CompanyName);
                var safeRoleName = System.Net.WebUtility.HtmlEncode(roleName);
                var loginUrl = AppConfigHelper.Get("App:BaseUrl", "http://localhost:57791").TrimEnd('/') + "/Auth/Login";
                var subject = $"[RMS] Bạn đã được thêm vào công ty {company.CompanyName}";
                var body = $@"
                    <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:600px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                        <h2 style='color:#2563eb;'>Xin chào,</h2>
                        <p>Bạn vừa được thêm vào đội ngũ nhân sự của <b>{safeCompany}</b> trên hệ thống NexusTalent.</p>
                        <div style='background-color:#f8fafc;border-left:4px solid #2563eb;padding:16px;margin:20px 0;'>
                            <p style='margin:4px 0;'><b>Công ty:</b> {safeCompany}</p>
                            <p style='margin:4px 0;'><b>Vai trò được chỉ định:</b> <span style='color:#1d4ed8;font-weight:bold;'>{safeRoleName}</span></p>
                            <p style='margin:4px 0;'><b>Email đăng nhập:</b> {System.Net.WebUtility.HtmlEncode(existingUser.Email)}</p>
                        </div>
                        <p>Bạn có thể đăng nhập bằng tài khoản hiện tại để truy cập Cổng quản trị tuyển dụng của công ty.</p>
                        <p style='margin-top:24px;'><a href='{loginUrl}' style='background-color:#2563eb;color:#fff;padding:10px 20px;text-decoration:none;border-radius:6px;font-weight:bold;display:inline-block;'>Đăng nhập ngay</a></p>
                    </div>";

                try
                {
                    await _emailService.SendEmailAsync(existingUser.Email, subject, body);
                }
                catch
                {
                    // Email delivery failure should not revert the transaction if member was added
                }

                return new CompanyMemberResultDto
                {
                    Success = true,
                    Message = $"Đã thêm thành công thành viên {dto.FullName} ({existingUser.Email}) vào công ty với vai trò {roleName}."
                };
            }
            else
            {
                // Create new user account with cryptographically random temporary password
                var tempPassword = GenerateStrongTempPassword();
                var newUser = new User
                {
                    Email = normalizedEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword),
                    Role = "EMPLOYER",
                    IsEmailVerified = true,
                    Status = "ACTIVE",
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _unitOfWork.Users.Add(newUser);
                _unitOfWork.Complete();

                // Save profile details in Candidate table for name/phone mapping
                var candidateProfile = new Candidate
                {
                    UserId = newUser.Id,
                    FullName = dto.FullName.Trim(),
                    Phone = dto.Phone?.Trim(),
                    JobSearchStatus = false,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _unitOfWork.Candidates.Add(candidateProfile);

                var resolvedPerms2 = (dto.Permissions != null && dto.Permissions.Any())
                    ? EmployerPermissionCatalog.Expand(null, dto.Permissions)
                    : EmployerPermissionCatalog.ResolvePermissions(normalizedRole, null);
                var newMember = new CompanyMember
                {
                    CompanyId = companyId,
                    UserId = newUser.Id,
                    CompanyRole = normalizedRole,
                    PermissionsJson = System.Text.Json.JsonSerializer.Serialize(resolvedPerms2),
                    JoinedAt = DateTime.Now
                };
                _unitOfWork.CompanyMembers.Add(newMember);
                _unitOfWork.Complete();

                var roleName = GetRoleDisplayName(normalizedRole);
                var safeFullName = System.Net.WebUtility.HtmlEncode(dto.FullName.Trim());
                var safeCompany = System.Net.WebUtility.HtmlEncode(company.CompanyName);
                var safeRoleName = System.Net.WebUtility.HtmlEncode(roleName);
                var loginUrl = AppConfigHelper.Get("App:BaseUrl", "http://localhost:57791").TrimEnd('/') + "/Auth/Login";
                var subject = $"[RMS] Lời mời tham gia đội ngũ {company.CompanyName}";
                var body = $@"
                    <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:600px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                        <h2 style='color:#2563eb;'>Lời mời tham gia doanh nghiệp</h2>
                        <p>Xin chào <b>{safeFullName}</b>,</p>
                        <p>Bạn đã được mời tham gia vào đội ngũ tuyển dụng của <b>{safeCompany}</b> với vai trò: <b style='color:#1d4ed8;'>{safeRoleName}</b>.</p>
                        <p>Hệ thống đã tạo cho bạn một tài khoản đăng nhập với thông tin sau:</p>
                        <div style='background-color:#f1f5f9;border-left:4px solid #3b82f6;padding:16px;margin:20px 0;'>
                            <p style='margin:4px 0;'><b>Email:</b> {System.Net.WebUtility.HtmlEncode(newUser.Email)}</p>
                            <p style='margin:4px 0;'><b>Mật khẩu tạm thời:</b> <code style='background:#e2e8f0;padding:2px 8px;border-radius:4px;font-size:15px;color:#1e293b;font-weight:bold;'>{tempPassword}</code></p>
                        </div>
                        <p style='color:#e11d48;font-size:13px;'>* Vì lý do an toàn, vui lòng đăng nhập và đổi mật khẩu mới ngay trong lần truy cập đầu tiên.</p>
                        <p style='margin-top:24px;'><a href='{loginUrl}' style='background-color:#2563eb;color:#fff;padding:10px 20px;text-decoration:none;border-radius:6px;font-weight:bold;display:inline-block;'>Truy cập hệ thống</a></p>
                    </div>";

                try
                {
                    await _emailService.SendEmailAsync(newUser.Email, subject, body);
                }
                catch
                {
                    // Log or handle email failure gracefully
                }

                return new CompanyMemberResultDto
                {
                    Success = true,
                    Message = $"Đã tạo tài khoản và gửi thông tin đăng nhập thành công đến {dto.Email}."
                };
            }
        }

        public async Task<CompanyMemberResultDto> UpdateMemberRoleAsync(int companyId, int memberUserId, string newRole, int requesterUserId)
        {
            var normalizedRole = (newRole ?? string.Empty).Trim().ToUpper();
            if (normalizedRole != "ADMIN" && normalizedRole != "HR_MANAGER" && normalizedRole != "HR_STAFF")
            {
                return new CompanyMemberResultDto { Success = false, Message = "Vai trò mới không hợp lệ." };
            }

            var requesterMembership = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == requesterUserId);

            if (requesterMembership == null || requesterMembership.CompanyRole != "ADMIN")
            {
                return new CompanyMemberResultDto
                {
                    Success = false,
                    Message = "Chỉ Quản trị viên (ADMIN) mới có quyền cập nhật vai trò của thành viên."
                };
            }

            var targetMember = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == memberUserId);

            if (targetMember == null)
            {
                return new CompanyMemberResultDto { Success = false, Message = "Không tìm thấy thành viên trong công ty." };
            }

            // Check if requester is demoting themselves from ADMIN
            if (memberUserId == requesterUserId && normalizedRole != "ADMIN")
            {
                var adminCount = _unitOfWork.CompanyMembers.GetAll()
                    .Count(m => m.CompanyId == companyId && m.CompanyRole == "ADMIN");

                if (adminCount <= 1)
                {
                    return new CompanyMemberResultDto
                    {
                        Success = false,
                        Message = "Bạn là Quản trị viên duy nhất của công ty, không thể tự giáng quyền của chính mình."
                    };
                }
            }

            targetMember.CompanyRole = normalizedRole;
            _unitOfWork.CompanyMembers.Update(targetMember);
            _unitOfWork.Complete();

            if (_notificationService != null && memberUserId != requesterUserId)
            {
                var company = _unitOfWork.Companies.GetById(companyId);
                await _notificationService.CreateUserNotificationAsync(
                    memberUserId,
                    "Cập nhật vai trò công ty",
                    $"Vai trò của bạn tại {company?.CompanyName ?? "doanh nghiệp"} đã được cập nhật thành {GetRoleDisplayName(normalizedRole)}.",
                    "/Employer/Member");
            }

            return new CompanyMemberResultDto
            {
                Success = true,
                Message = $"Đã cập nhật vai trò thành {GetRoleDisplayName(normalizedRole)} thành công."
            };
        }

        public async Task<CompanyMemberResultDto> UpdateMemberPermissionsAsync(int companyId, int memberUserId, List<string> groupKeys, List<string> permissionKeys, int requesterUserId)
        {
            var requesterMembership = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == requesterUserId);

            if (requesterMembership == null || requesterMembership.CompanyRole != "ADMIN")
            {
                return new CompanyMemberResultDto { Success = false, Message = "Chỉ Quản trị viên (ADMIN) mới có quyền phân quyền thành viên." };
            }

            var targetMember = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == memberUserId);
            if (targetMember == null)
            {
                return new CompanyMemberResultDto { Success = false, Message = "Không tìm thấy thành viên trong công ty." };
            }

            var expanded = EmployerPermissionCatalog.Expand(groupKeys, permissionKeys);
            if (!expanded.Any())
            {
                return new CompanyMemberResultDto { Success = false, Message = "Vui lòng chọn ít nhất 1 quyền cho thành viên." };
            }

            var inferredRole = EmployerPermissionCatalog.InferRole(expanded);
            if (memberUserId == requesterUserId && inferredRole != "ADMIN")
            {
                var adminCount = _unitOfWork.CompanyMembers.GetAll().Count(m => m.CompanyId == companyId && m.CompanyRole == "ADMIN");
                if (adminCount <= 1)
                {
                    return new CompanyMemberResultDto { Success = false, Message = "Bạn là Quản trị viên duy nhất, không thể tự thu hồi quyền quản trị của chính mình." };
                }
            }

            targetMember.PermissionsJson = System.Text.Json.JsonSerializer.Serialize(expanded);
            targetMember.CompanyRole = inferredRole;
            _unitOfWork.CompanyMembers.Update(targetMember);
            _unitOfWork.Complete();

            if (_notificationService != null && memberUserId != requesterUserId)
            {
                var company = _unitOfWork.Companies.GetById(companyId);
                await _notificationService.CreateUserNotificationAsync(
                    memberUserId,
                    "Cập nhật phân quyền công ty",
                    $"Quyền truy cập của bạn tại {company?.CompanyName ?? "doanh nghiệp"} vừa được cập nhật ({expanded.Count} quyền).",
                    "/Employer/Member");
            }

            return new CompanyMemberResultDto
            {
                Success = true,
                Message = $"Đã lưu phân quyền thành công ({expanded.Count} quyền, vai trò tương ứng: {GetRoleDisplayName(inferredRole)})."
            };
        }

        public async Task<CompanyMemberResultDto> RemoveMemberAsync(int companyId, int memberUserId, int requesterUserId)
        {
            var requesterMembership = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == requesterUserId);

            if (requesterMembership == null || requesterMembership.CompanyRole != "ADMIN")
            {
                return new CompanyMemberResultDto
                {
                    Success = false,
                    Message = "Chỉ Quản trị viên (ADMIN) mới có quyền xóa thành viên khỏi công ty."
                };
            }

            var targetMember = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == memberUserId);

            if (targetMember == null)
            {
                return new CompanyMemberResultDto { Success = false, Message = "Không tìm thấy thành viên trong công ty." };
            }

            // Prevent sole admin from deleting themselves
            if (memberUserId == requesterUserId)
            {
                var adminCount = _unitOfWork.CompanyMembers.GetAll()
                    .Count(m => m.CompanyId == companyId && m.CompanyRole == "ADMIN");

                if (adminCount <= 1)
                {
                    return new CompanyMemberResultDto
                    {
                        Success = false,
                        Message = "Bạn là Quản trị viên duy nhất, không thể tự rời khỏi tổ chức công ty."
                    };
                }
            }

            RemoveMembershipAndNormalizeAccount(targetMember);

            return new CompanyMemberResultDto
            {
                Success = true,
                Message = "Đã xóa thành viên khỏi công ty thành công."
            };
        }

        public async Task<CompanyMemberResultDto> LeaveCompanyAsync(int companyId, int userId)
        {
            var membership = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == userId);

            if (membership == null)
            {
                return new CompanyMemberResultDto
                {
                    Success = false,
                    Message = "Bạn hiện không còn là thành viên của công ty này."
                };
            }

            if (string.Equals(membership.CompanyRole, "ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                var adminCount = _unitOfWork.CompanyMembers.GetAll()
                    .Count(m => m.CompanyId == companyId && string.Equals(m.CompanyRole, "ADMIN", StringComparison.OrdinalIgnoreCase));

                if (adminCount <= 1)
                {
                    return new CompanyMemberResultDto
                    {
                        Success = false,
                        Message = "Bạn là ADMIN duy nhất. Hãy chuyển quyền ADMIN cho thành viên khác trước khi rời công ty."
                    };
                }
            }

            var roleAfterLeaving = RemoveMembershipAndNormalizeAccount(membership);
            var message = string.Equals(roleAfterLeaving, "CANDIDATE", StringComparison.OrdinalIgnoreCase)
                ? "Bạn đã rời công ty. Tài khoản đã trở về vai trò Ứng viên; hồ sơ cá nhân vẫn được giữ lại."
                : "Bạn đã rời công ty. Quyền thành viên công ty này đã được thu hồi.";

            return new CompanyMemberResultDto
            {
                Success = true,
                Message = message,
                Data = roleAfterLeaving
            };
        }

        private string RemoveMembershipAndNormalizeAccount(CompanyMember membership)
        {
            var hasAnotherCompany = _unitOfWork.CompanyMembers.GetAll()
                .Any(m => m.UserId == membership.UserId && m.CompanyId != membership.CompanyId);
            var user = _unitOfWork.Users.GetById(membership.UserId);

            _unitOfWork.CompanyMembers.Remove(membership);

            if (!hasAnotherCompany && user != null && !string.Equals(user.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                user.Role = "CANDIDATE";
                user.UpdatedAt = DateTime.Now;

                var candidateProfile = _unitOfWork.Candidates.GetAll()
                    .FirstOrDefault(candidate => candidate.UserId == user.Id);

                if (candidateProfile == null)
                {
                    _unitOfWork.Candidates.Add(new Candidate
                    {
                        UserId = user.Id,
                        FullName = user.Email?.Split('@').FirstOrDefault() ?? "Ứng viên",
                        JobSearchStatus = false,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    });
                }
                else if (candidateProfile.IsDeleted)
                {
                    candidateProfile.IsDeleted = false;
                    candidateProfile.UpdatedAt = DateTime.Now;
                }
            }

            foreach (var refreshToken in _unitOfWork.UserRefreshTokens.GetAll()
                         .Where(token => token.UserId == membership.UserId && !token.IsRevoked))
            {
                refreshToken.IsRevoked = true;
            }

            _unitOfWork.Complete();
            return user?.Role ?? "CANDIDATE";
        }

        private static int GetRolePriority(string role)
        {
            switch (role?.ToUpper())
            {
                case "ADMIN": return 1;
                case "HR_MANAGER": return 2;
                case "HR_STAFF": return 3;
                default: return 4;
            }
        }

        private static string GetRoleDisplayName(string role)
        {
            switch (role?.ToUpper())
            {
                case "ADMIN": return "Quản trị viên (ADMIN)";
                case "HR_MANAGER": return "Trưởng nhóm tuyển dụng (HR Manager)";
                case "HR_STAFF": return "Chuyên viên tuyển dụng (HR Staff)";
                default: return role;
            }
        }

        private static string GenerateStrongTempPassword()
        {
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnopqrstuvwxyz";
            const string digits = "23456789";
            const string special = "@#$%!";
            const string all = upper + lower + digits + special;

            var chars = new char[12];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                byte[] buf = new byte[12];
                rng.GetBytes(buf);
                chars[0] = upper[buf[0] % upper.Length];
                chars[1] = lower[buf[1] % lower.Length];
                chars[2] = digits[buf[2] % digits.Length];
                chars[3] = special[buf[3] % special.Length];
                for (int i = 4; i < 12; i++) chars[i] = all[buf[i] % all.Length];

                // Shuffle Fisher-Yates
                rng.GetBytes(buf);
                for (int i = 11; i > 0; i--)
                {
                    int j = buf[i] % (i + 1);
                    (chars[i], chars[j]) = (chars[j], chars[i]);
                }
            }
            return new string(chars);
        }
    }
}
