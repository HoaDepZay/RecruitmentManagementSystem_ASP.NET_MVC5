using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.Json;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class StaffService : IStaffService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IPermissionService _permissionService;

        public StaffService(IUnitOfWork unitOfWork, IEmailService emailService, IPermissionService permissionService)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _permissionService = permissionService;
        }

        public List<StaffListItemDto> GetAllStaff(string search = null)
        {
            var staffUsers = _unitOfWork.Users.GetAll()
                .Where(u => !u.IsDeleted && u.IsInternalStaff && string.Equals(u.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var profiles = _unitOfWork.InternalStaffProfiles.GetAll().ToDictionary(p => p.UserId, p => p);
            var groups = _unitOfWork.PermissionGroups.GetAll().ToDictionary(g => g.Id, g => g.Name);
            var staffGroups = _unitOfWork.StaffPermissionGroups.GetAll().ToList();
            var directPerms = _unitOfWork.StaffDirectPermissions.GetAll().Where(d => d.IsActive).ToList();

            var result = staffUsers.Select(u =>
            {
                profiles.TryGetValue(u.Id, out var prof);
                var gNames = staffGroups.Where(sg => sg.StaffUserId == u.Id && groups.ContainsKey(sg.GroupId))
                    .Select(sg => groups[sg.GroupId])
                    .ToList();
                return new StaffListItemDto
                {
                    UserId = u.Id,
                    Email = u.Email,
                    FullName = prof?.FullName ?? (u.IsSuperAdmin ? "Super Administrator" : u.Email),
                    Phone = prof?.Phone,
                    DepartmentNote = prof?.DepartmentNote ?? (u.IsSuperAdmin ? "Ban Quản trị Hệ thống" : ""),
                    Status = prof?.Status ?? (u.Status == "ACTIVE" ? "ACTIVE" : "SUSPENDED"),
                    IsSuperAdmin = u.IsSuperAdmin,
                    JoinedAt = prof?.JoinedAt ?? u.CreatedAt,
                    GroupNames = gNames,
                    DirectPermissionCount = directPerms.Count(d => d.StaffUserId == u.Id)
                };
            });

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                result = result.Where(s =>
                    (s.Email != null && s.Email.ToLower().Contains(term)) ||
                    (s.FullName != null && s.FullName.ToLower().Contains(term)) ||
                    (s.DepartmentNote != null && s.DepartmentNote.ToLower().Contains(term)));
            }

            return result.OrderByDescending(s => s.IsSuperAdmin).ThenByDescending(s => s.JoinedAt).ToList();
        }

        public StaffDetailDto GetStaffDetail(int staffUserId)
        {
            var user = _unitOfWork.Users.GetById(staffUserId);
            if (user == null || user.IsDeleted || !user.IsInternalStaff) return null;

            var prof = _unitOfWork.InternalStaffProfiles.GetAll().FirstOrDefault(p => p.UserId == staffUserId);
            var assignedGroupIds = _unitOfWork.StaffPermissionGroups.GetAll()
                .Where(sg => sg.StaffUserId == staffUserId)
                .Select(sg => sg.GroupId)
                .ToList();
            var groups = _unitOfWork.PermissionGroups.GetAll().ToDictionary(g => g.Id, g => g.Name);
            var perms = _unitOfWork.Permissions.GetAll().ToDictionary(p => p.Id, p => p);
            var users = _unitOfWork.Users.GetAll().ToDictionary(u => u.Id, u => u.Email);

            var directList = _unitOfWork.StaffDirectPermissions.GetAll()
                .Where(d => d.StaffUserId == staffUserId && d.IsActive)
                .OrderByDescending(d => d.CreatedAt)
                .Select(d => new StaffDirectPermissionItemDto
                {
                    Id = d.Id,
                    PermissionId = d.PermissionId,
                    PermissionCode = perms.ContainsKey(d.PermissionId) ? perms[d.PermissionId].Code : "",
                    PermissionName = perms.ContainsKey(d.PermissionId) ? perms[d.PermissionId].Name : "",
                    ModuleGroup = perms.ContainsKey(d.PermissionId) ? perms[d.PermissionId].ModuleGroup : "",
                    CanDelegate = d.SourceType != "DELEGATED" && d.CanDelegate,
                    SourceType = d.SourceType,
                    GrantedByEmail = d.GrantedByUserId.HasValue && users.ContainsKey(d.GrantedByUserId.Value) ? users[d.GrantedByUserId.Value] : "Hệ thống",
                    ExpiresAt = d.ExpiresAt,
                    IsActive = d.IsActive,
                    CreatedAt = d.CreatedAt
                }).ToList();

            return new StaffDetailDto
            {
                UserId = user.Id,
                Email = user.Email,
                FullName = prof?.FullName ?? (user.IsSuperAdmin ? "Super Administrator" : user.Email),
                Phone = prof?.Phone,
                DepartmentNote = prof?.DepartmentNote,
                Status = prof?.Status ?? (user.Status == "ACTIVE" ? "ACTIVE" : "SUSPENDED"),
                IsSuperAdmin = user.IsSuperAdmin,
                JoinedAt = prof?.JoinedAt ?? user.CreatedAt,
                AssignedGroupIds = assignedGroupIds,
                AssignedGroupNames = assignedGroupIds.Where(gid => groups.ContainsKey(gid)).Select(gid => groups[gid]).ToList(),
                DirectPermissions = directList,
                EffectivePermissions = _permissionService.GetEffectivePermissions(staffUserId)
            };
        }

        public List<StaffInvitationItemDto> GetAllInvitations()
        {
            var invs = _unitOfWork.InternalStaffInvitations.GetAll()
                .OrderByDescending(i => i.CreatedAt)
                .ToList();
            var users = _unitOfWork.Users.GetAll().Where(u => !u.IsDeleted).ToList();
            var emailById = users.ToDictionary(u => u.Id, u => u.Email);
            var staffIdByEmail = users.Where(u => u.IsInternalStaff)
                .GroupBy(u => u.Email.ToLower())
                .ToDictionary(g => g.Key, g => g.First().Id);

            return invs.Select(i => new StaffInvitationItemDto
            {
                Id = i.Id,
                Email = i.Email,
                FullName = i.FullName,
                DepartmentNote = i.DepartmentNote,
                Status = (i.Status == "PENDING" && i.ExpiresAt < DateTime.Now) ? "EXPIRED" : i.Status,
                ExpiresAt = i.ExpiresAt,
                CreatedAt = i.CreatedAt,
                InvitedByEmail = emailById.ContainsKey(i.InvitedByUserId) ? emailById[i.InvitedByUserId] : "Admin",
                AcceptedUserId = staffIdByEmail.TryGetValue(i.Email.ToLower(), out var uid) ? uid : (int?)null
            }).ToList();
        }

        public InvitationDetailDto GetInvitationDetail(int invitationId)
        {
            var inv = _unitOfWork.InternalStaffInvitations.GetById(invitationId);
            if (inv == null) return null;

            var inviter = _unitOfWork.Users.GetById(inv.InvitedByUserId);
            var staffUser = _unitOfWork.Users.GetAll()
                .FirstOrDefault(u => !u.IsDeleted && u.IsInternalStaff && u.Email.ToLower() == inv.Email.ToLower());

            var groupIds = string.IsNullOrWhiteSpace(inv.InitialGroupIdsJson)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(inv.InitialGroupIdsJson) ?? new List<int>();
            var initPerms = string.IsNullOrWhiteSpace(inv.InitialPermissionsJson)
                ? new List<InitialPermissionConfigDto>()
                : JsonSerializer.Deserialize<List<InitialPermissionConfigDto>>(inv.InitialPermissionsJson) ?? new List<InitialPermissionConfigDto>();

            return new InvitationDetailDto
            {
                Id = inv.Id,
                Email = inv.Email,
                FullName = inv.FullName,
                DepartmentNote = inv.DepartmentNote,
                Status = (inv.Status == "PENDING" && inv.ExpiresAt < DateTime.Now) ? "EXPIRED" : inv.Status,
                ExpiresAt = inv.ExpiresAt,
                CreatedAt = inv.CreatedAt,
                InvitedByEmail = inviter?.Email ?? "Admin",
                AcceptedUserId = staffUser?.Id,
                GroupIds = groupIds,
                InitialPermissions = initPerms
            };
        }

        public (bool Success, string Message) UpdateInvitationPermissions(int actorUserId, int invitationId, List<int> groupIds, List<int> permissionIds, List<int> delegatablePermissionIds)
        {
            var inv = _unitOfWork.InternalStaffInvitations.GetById(invitationId);
            if (inv == null || inv.Status == "ACCEPTED" || inv.Status == "REVOKED")
            {
                return (false, "Không thể chỉnh sửa quyền cho lời mời đã kích hoạt hoặc đã thu hồi.");
            }

            var delSet = (delegatablePermissionIds ?? new List<int>()).ToHashSet();
            var initPerms = (permissionIds ?? new List<int>()).Distinct()
                .Select(pid => new InitialPermissionConfigDto { PermissionId = pid, CanDelegate = delSet.Contains(pid) })
                .ToList();

            inv.InitialGroupIdsJson = JsonSerializer.Serialize(groupIds ?? new List<int>());
            inv.InitialPermissionsJson = JsonSerializer.Serialize(initPerms);
            _unitOfWork.InternalStaffInvitations.Update(inv);
            _unitOfWork.StaffAuditLogs.Add(new StaffAuditLog
            {
                ActorUserId = actorUserId,
                ActionType = "UPDATE_INVITATION_PERMISSIONS",
                Detail = $"Cập nhật quyền ban đầu cho lời mời {inv.Email}."
            });
            _unitOfWork.Complete();
            return (true, "Đã cập nhật danh sách nhóm quyền & quyền cho lời mời.");
        }

        public async Task<(bool Success, string Message)> InviteStaffAsync(int inviterUserId, InviteStaffDto dto, string acceptBaseUrl)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.FullName))
            {
                return (false, "Vui lòng nhập đầy đủ Email và Họ tên nhân viên.");
            }

            string emailNorm = dto.Email.Trim().ToLowerInvariant();
            try
            {
                var parsed = new MailAddress(emailNorm);
                if (!string.Equals(parsed.Address, emailNorm, StringComparison.OrdinalIgnoreCase))
                    return (false, "Địa chỉ email không đúng định dạng.");
            }
            catch
            {
                return (false, "Địa chỉ email không đúng định dạng.");
            }

            var existingUser = _unitOfWork.Users.GetAll().FirstOrDefault(u => !u.IsDeleted && u.Email.ToLower() == emailNorm);
            if (existingUser != null)
            {
                if (!existingUser.IsInternalStaff)
                {
                    string roleLabel = string.Equals(existingUser.Role, "EMPLOYER", StringComparison.OrdinalIgnoreCase) ? "Nhà tuyển dụng" : "Ứng viên";
                    return (false, $"Email '{emailNorm}' đã tồn tại trên hệ thống với tư cách {roleLabel}. Không được phép mời làm nhân viên nội bộ NexusTalent.");
                }
                return (false, $"Email '{emailNorm}' đã là nhân viên nội bộ của NexusTalent.");
            }

            var pendingInvite = _unitOfWork.InternalStaffInvitations.GetAll()
                .FirstOrDefault(i => i.Email.ToLower() == emailNorm && i.Status == "PENDING" && i.ExpiresAt > DateTime.Now);
            if (pendingInvite != null)
            {
                return (false, $"Đã có lời mời đang chờ xác nhận cho '{emailNorm}'. Bạn có thể bấm Gửi lại email mời.");
            }

            var delSet = (dto.DelegatablePermissionIds ?? new List<int>()).ToHashSet();
            var initPerms = (dto.PermissionIds ?? new List<int>()).Distinct()
                .Select(pid => new InitialPermissionConfigDto { PermissionId = pid, CanDelegate = delSet.Contains(pid) })
                .ToList();

            var token = Guid.NewGuid().ToString("N");
            var invite = new InternalStaffInvitation
            {
                Email = emailNorm,
                FullName = dto.FullName.Trim(),
                DepartmentNote = dto.DepartmentNote?.Trim(),
                Token = token,
                Status = "PENDING",
                InitialGroupIdsJson = JsonSerializer.Serialize(dto.GroupIds ?? new List<int>()),
                InitialPermissionsJson = JsonSerializer.Serialize(initPerms),
                InvitedByUserId = inviterUserId,
                ExpiresAt = DateTime.Now.AddHours(48)
            };
            _unitOfWork.InternalStaffInvitations.Add(invite);
            _unitOfWork.StaffAuditLogs.Add(new StaffAuditLog
            {
                ActorUserId = inviterUserId,
                ActionType = "INVITE_STAFF",
                Detail = $"Gửi lời mời nhân sự tới {emailNorm} (Hạn 48 giờ)."
            });
            _unitOfWork.Complete();

            await SendInviteEmailAsync(invite, acceptBaseUrl);
            return (true, $"Đã gửi email mời nhân viên tới {emailNorm} (hiệu lực 48 giờ).");
        }

        public async Task<(bool Success, string Message)> ResendInvitationAsync(int actorUserId, int invitationId, string acceptBaseUrl)
        {
            var inv = _unitOfWork.InternalStaffInvitations.GetById(invitationId);
            if (inv == null || inv.Status == "ACCEPTED" || inv.Status == "REVOKED")
            {
                return (false, "Lời mời không hợp lệ hoặc đã được chấp nhận/thu hồi.");
            }

            inv.Token = Guid.NewGuid().ToString("N");
            inv.Status = "PENDING";
            inv.ExpiresAt = DateTime.Now.AddHours(48);
            _unitOfWork.InternalStaffInvitations.Update(inv);
            _unitOfWork.StaffAuditLogs.Add(new StaffAuditLog
            {
                ActorUserId = actorUserId,
                ActionType = "RESEND_STAFF_INVITE",
                Detail = $"Gửi lại email mời tới {inv.Email} (gia hạn 48 giờ)."
            });
            _unitOfWork.Complete();

            await SendInviteEmailAsync(inv, acceptBaseUrl);
            return (true, $"Đã gửi lại email mời tới {inv.Email}.");
        }

        public (bool Success, string Message) RevokeInvitation(int actorUserId, int invitationId)
        {
            var inv = _unitOfWork.InternalStaffInvitations.GetById(invitationId);
            if (inv == null || inv.Status != "PENDING")
            {
                return (false, "Không thể thu hồi lời mời này.");
            }

            inv.Status = "REVOKED";
            _unitOfWork.InternalStaffInvitations.Update(inv);
            _unitOfWork.StaffAuditLogs.Add(new StaffAuditLog
            {
                ActorUserId = actorUserId,
                ActionType = "REVOKE_STAFF_INVITE",
                Detail = $"Thu hồi lời mời tới {inv.Email}."
            });
            _unitOfWork.Complete();
            return (true, $"Đã thu hồi lời mời của {inv.Email}.");
        }

        public InternalStaffInvitation GetValidInvitationByToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            return _unitOfWork.InternalStaffInvitations.GetAll()
                .FirstOrDefault(i => i.Token == token && i.Status == "PENDING" && i.ExpiresAt > DateTime.Now);
        }

        public (bool Success, string Message) AcceptInvitation(string token, string fullName, string phone, string password)
        {
            var inv = GetValidInvitationByToken(token);
            if (inv == null)
            {
                return (false, "Liên kết mời không hợp lệ hoặc đã hết hạn (quá 48 giờ).");
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                return (false, "Mật khẩu phải có ít nhất 6 ký tự.");
            }

            var existing = _unitOfWork.Users.GetAll().FirstOrDefault(u => !u.IsDeleted && u.Email.ToLower() == inv.Email.ToLower());
            if (existing != null)
            {
                return (false, "Email này đã tồn tại trên hệ thống.");
            }

            var user = new User
            {
                Email = inv.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = "ADMIN",
                Status = "ACTIVE",
                IsEmailVerified = true,
                IsInternalStaff = true,
                IsSuperAdmin = false,
                IsDeleted = false
            };
            _unitOfWork.Users.Add(user);
            _unitOfWork.Complete();

            _unitOfWork.InternalStaffProfiles.Add(new InternalStaffProfile
            {
                UserId = user.Id,
                FullName = string.IsNullOrWhiteSpace(fullName) ? inv.FullName : fullName.Trim(),
                Phone = phone?.Trim(),
                DepartmentNote = inv.DepartmentNote,
                Status = "ACTIVE",
                InvitedByUserId = inv.InvitedByUserId,
                JoinedAt = DateTime.Now
            });

            // Gán Nhóm quyền ban đầu
            if (!string.IsNullOrWhiteSpace(inv.InitialGroupIdsJson))
            {
                var groupIds = JsonSerializer.Deserialize<List<int>>(inv.InitialGroupIdsJson) ?? new List<int>();
                foreach (var gid in groupIds.Distinct())
                {
                    _unitOfWork.StaffPermissionGroups.Add(new StaffPermissionGroup
                    {
                        StaffUserId = user.Id,
                        GroupId = gid,
                        AssignedByUserId = inv.InvitedByUserId
                    });
                }
            }

            // Gán Quyền lẻ ban đầu
            if (!string.IsNullOrWhiteSpace(inv.InitialPermissionsJson))
            {
                var perms = JsonSerializer.Deserialize<List<InitialPermissionConfigDto>>(inv.InitialPermissionsJson) ?? new List<InitialPermissionConfigDto>();
                foreach (var p in perms)
                {
                    _unitOfWork.StaffDirectPermissions.Add(new StaffDirectPermission
                    {
                        StaffUserId = user.Id,
                        PermissionId = p.PermissionId,
                        CanDelegate = p.CanDelegate,
                        SourceType = "ADMIN_GRANTED",
                        GrantedByUserId = inv.InvitedByUserId,
                        IsActive = true
                    });
                }
            }

            inv.Status = "ACCEPTED";
            _unitOfWork.InternalStaffInvitations.Update(inv);
            _unitOfWork.StaffAuditLogs.Add(new StaffAuditLog
            {
                ActorUserId = user.Id,
                TargetUserId = user.Id,
                ActionType = "ACCEPT_STAFF_INVITE",
                Detail = $"Nhân viên {user.Email} đã kích hoạt tài khoản nội bộ NexusTalent."
            });
            _unitOfWork.Complete();

            return (true, "Kích hoạt tài khoản nhân viên NexusTalent thành công! Bạn có thể đăng nhập ngay.");
        }

        public (bool Success, string Message) ToggleStaffStatus(int actorUserId, int staffUserId)
        {
            if (actorUserId == staffUserId) return (false, "Bạn không thể tự khóa tài khoản của chính mình.");
            var user = _unitOfWork.Users.GetById(staffUserId);
            if (user == null || !user.IsInternalStaff) return (false, "Không tìm thấy nhân viên.");
            if (user.IsSuperAdmin) return (false, "Không thể khóa tài khoản Super Admin.");

            var prof = _unitOfWork.InternalStaffProfiles.GetAll().FirstOrDefault(p => p.UserId == staffUserId);
            bool currentlyActive = string.Equals(user.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase);

            user.Status = currentlyActive ? "BLOCKED" : "ACTIVE";
            user.UpdatedAt = DateTime.Now;
            _unitOfWork.Users.Update(user);

            if (prof != null)
            {
                prof.Status = currentlyActive ? "SUSPENDED" : "ACTIVE";
                _unitOfWork.InternalStaffProfiles.Update(prof);
            }

            _unitOfWork.StaffAuditLogs.Add(new StaffAuditLog
            {
                ActorUserId = actorUserId,
                TargetUserId = staffUserId,
                ActionType = currentlyActive ? "SUSPEND_STAFF" : "ACTIVATE_STAFF",
                Detail = $"Đổi trạng thái nhân viên {user.Email} -> {user.Status}."
            });
            _unitOfWork.Complete();
            return (true, currentlyActive ? $"Đã tạm khóa tài khoản nhân viên {user.Email}." : $"Đã kích hoạt lại tài khoản {user.Email}.");
        }

        private async Task SendInviteEmailAsync(InternalStaffInvitation inv, string acceptBaseUrl)
        {
            var link = $"{acceptBaseUrl.TrimEnd('/')}/Auth/AcceptStaffInvite?token={inv.Token}";
            var safeName = WebUtility.HtmlEncode(inv.FullName ?? "bạn");
            var safeEmail = WebUtility.HtmlEncode(inv.Email ?? "");
            var subject = "[NexusTalent] Lời mời tham gia đội ngũ Quản trị Nội bộ";
            var body = $@"
<div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 24px; border: 1px solid #e2e8f0; border-radius: 12px;'>
    <h2 style='color: #4f46e5; margin-top: 0;'>Chào mừng {safeName} đến với NexusTalent!</h2>
    <p>Bạn đã được Quản trị viên mời tham gia hệ thống quản trị nội bộ của <strong>NexusTalent</strong> với email: <strong>{safeEmail}</strong>.</p>
    <p>Vui lòng nhấn vào nút bên dưới để thiết lập mật khẩu và kích hoạt tài khoản của bạn (liên kết có hiệu lực trong <strong>48 giờ</strong>):</p>
    <p style='margin: 24px 0;'>
        <a href='{link}' style='background: #4f46e5; color: #ffffff; padding: 12px 24px; text-decoration: none; border-radius: 8px; font-weight: bold; display: inline-block;'>
            Kích hoạt Tài khoản Nhân viên
        </a>
    </p>
    <p style='color: #64748b; font-size: 12px;'>Hoặc sao chép liên kết: {link}</p>
</div>";
            try
            {
                await _emailService.SendEmailAsync(inv.Email, subject, body);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[StaffInvite Email Warning] {ex.Message}");
            }
        }
    }
}
