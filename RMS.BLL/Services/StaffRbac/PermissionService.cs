using System;
using System.Collections.Generic;
using System.Linq;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PermissionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public EffectivePermissionSetDto GetEffectivePermissions(int userId)
        {
            var result = new EffectivePermissionSetDto();
            var user = _unitOfWork.Users.GetById(userId);
            if (user == null || user.IsDeleted || !string.Equals(user.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase))
            {
                return result;
            }

            if (!string.Equals(user.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                return result;
            }

            var allPerms = _unitOfWork.Permissions.GetAll().ToList();
            if (user.IsSuperAdmin)
            {
                result.IsSuperAdmin = true;
                foreach (var p in allPerms)
                {
                    result.AllowedCodes.Add(p.Code);
                    result.DelegatableCodes.Add(p.Code);
                    result.Details.Add(new EffectivePermissionDetailDto
                    {
                        PermissionId = p.Id,
                        Code = p.Code,
                        Name = p.Name,
                        ModuleGroup = p.ModuleGroup,
                        CanDelegate = true,
                        SourceSummary = "Super Admin (Toàn quyền)"
                    });
                }
                return result;
            }

            var staffProfile = _unitOfWork.InternalStaffProfiles.GetAll().FirstOrDefault(sp => sp.UserId == userId);
            if (staffProfile != null && !string.Equals(staffProfile.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase))
            {
                return result;
            }

            var now = DateTime.Now;
            var permById = allPerms.ToDictionary(p => p.Id, p => p);
            var detailMap = new Dictionary<int, EffectivePermissionDetailDto>();

            // 1. Quyền từ Nhóm quyền
            var assignedGroupIds = _unitOfWork.StaffPermissionGroups.GetAll()
                .Where(spg => spg.StaffUserId == userId)
                .Select(spg => spg.GroupId)
                .ToList();

            if (assignedGroupIds.Any())
            {
                var activeGroups = _unitOfWork.PermissionGroups.GetAll()
                    .Where(g => assignedGroupIds.Contains(g.Id) && g.IsActive)
                    .ToDictionary(g => g.Id, g => g.Name);

                var groupItems = _unitOfWork.PermissionGroupItems.GetAll()
                    .Where(gi => activeGroups.ContainsKey(gi.GroupId))
                    .ToList();

                foreach (var gi in groupItems)
                {
                    if (!permById.TryGetValue(gi.PermissionId, out var perm)) continue;
                    result.AllowedCodes.Add(perm.Code);
                    if (gi.CanDelegate) result.DelegatableCodes.Add(perm.Code);

                    if (!detailMap.TryGetValue(perm.Id, out var existing))
                    {
                        detailMap[perm.Id] = new EffectivePermissionDetailDto
                        {
                            PermissionId = perm.Id,
                            Code = perm.Code,
                            Name = perm.Name,
                            ModuleGroup = perm.ModuleGroup,
                            CanDelegate = gi.CanDelegate,
                            SourceSummary = $"Nhóm: {activeGroups[gi.GroupId]}"
                        };
                    }
                    else
                    {
                        if (gi.CanDelegate) existing.CanDelegate = true;
                        existing.SourceSummary += $", {activeGroups[gi.GroupId]}";
                    }
                }
            }

            // 2. Quyền lẻ / Được duyệt / Được ủy quyền
            var directPerms = _unitOfWork.StaffDirectPermissions.GetAll()
                .Where(dp => dp.StaffUserId == userId && dp.IsActive && (!dp.ExpiresAt.HasValue || dp.ExpiresAt.Value > now))
                .ToList();

            var grantorIds = directPerms.Where(d => d.GrantedByUserId.HasValue).Select(d => d.GrantedByUserId.Value).Distinct().ToList();
            var grantorEmails = grantorIds.Any()
                ? _unitOfWork.Users.GetAll().Where(u => grantorIds.Contains(u.Id)).ToDictionary(u => u.Id, u => u.Email)
                : new Dictionary<int, string>();

            foreach (var dp in directPerms)
            {
                if (!permById.TryGetValue(dp.PermissionId, out var perm)) continue;

                // Chống ủy quyền bắc cầu: nếu SourceType == DELEGATED thì ép CanDelegate = false
                bool effectiveDelegate = dp.SourceType != "DELEGATED" && dp.CanDelegate;

                result.AllowedCodes.Add(perm.Code);
                if (effectiveDelegate) result.DelegatableCodes.Add(perm.Code);

                string srcLabel = dp.SourceType switch
                {
                    "DELEGATED" => $"Ủy quyền từ {(dp.GrantedByUserId.HasValue && grantorEmails.ContainsKey(dp.GrantedByUserId.Value) ? grantorEmails[dp.GrantedByUserId.Value] : "đồng nghiệp")}",
                    "REQUEST_APPROVED" => "Admin duyệt yêu cầu",
                    _ => "Admin cấp trực tiếp"
                };

                if (!detailMap.TryGetValue(perm.Id, out var existing))
                {
                    detailMap[perm.Id] = new EffectivePermissionDetailDto
                    {
                        PermissionId = perm.Id,
                        Code = perm.Code,
                        Name = perm.Name,
                        ModuleGroup = perm.ModuleGroup,
                        CanDelegate = effectiveDelegate,
                        SourceSummary = srcLabel,
                        ExpiresAt = dp.ExpiresAt
                    };
                }
                else
                {
                    if (effectiveDelegate) existing.CanDelegate = true;
                    existing.SourceSummary += $" + {srcLabel}";
                }
            }

            result.Details = detailMap.Values.OrderBy(d => d.ModuleGroup).ThenBy(d => d.Name).ToList();
            return result;
        }

        public bool HasPermission(int userId, string permissionCode)
        {
            if (string.IsNullOrWhiteSpace(permissionCode)) return false;
            var effective = GetEffectivePermissions(userId);
            return effective.IsSuperAdmin || effective.AllowedCodes.Contains(permissionCode);
        }

        public List<Permission> GetAllPermissions()
        {
            return _unitOfWork.Permissions.GetAll()
                .OrderBy(p => p.ModuleGroup)
                .ThenBy(p => p.Id)
                .ToList();
        }

        public List<PermissionGroupDto> GetAllGroups()
        {
            var groups = _unitOfWork.PermissionGroups.GetAll().OrderBy(g => g.Id).ToList();
            var items = _unitOfWork.PermissionGroupItems.GetAll().ToList();
            var perms = _unitOfWork.Permissions.GetAll().ToDictionary(p => p.Id, p => p);
            var staffGroups = _unitOfWork.StaffPermissionGroups.GetAll().ToList();

            return groups.Select(g => new PermissionGroupDto
            {
                Id = g.Id,
                Code = g.Code,
                Name = g.Name,
                Description = g.Description,
                IsSystemDefault = g.IsSystemDefault,
                IsActive = g.IsActive,
                MemberCount = staffGroups.Count(sg => sg.GroupId == g.Id),
                Items = items.Where(i => i.GroupId == g.Id && perms.ContainsKey(i.PermissionId))
                    .Select(i => new PermissionGroupItemViewDto
                    {
                        PermissionId = i.PermissionId,
                        Code = perms[i.PermissionId].Code,
                        Name = perms[i.PermissionId].Name,
                        ModuleGroup = perms[i.PermissionId].ModuleGroup,
                        CanDelegate = i.CanDelegate
                    }).ToList()
            }).ToList();
        }

        public PermissionGroupDto GetGroupDetail(int groupId)
        {
            return GetAllGroups().FirstOrDefault(g => g.Id == groupId);
        }

        public (bool Success, string Message, int GroupId) SaveGroup(int actorUserId, SavePermissionGroupDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Code))
            {
                return (false, "Mã nhóm và Tên nhóm quyền không được để trống.", 0);
            }

            string codeUpper = dto.Code.Trim().ToUpperInvariant().Replace(" ", "_");
            var existingDuplicate = _unitOfWork.PermissionGroups.GetAll()
                .FirstOrDefault(g => g.Code == codeUpper && g.Id != dto.Id);
            if (existingDuplicate != null)
            {
                return (false, $"Mã nhóm quyền '{codeUpper}' đã tồn tại.", 0);
            }

            PermissionGroup group;
            if (dto.Id > 0)
            {
                group = _unitOfWork.PermissionGroups.GetById(dto.Id);
                if (group == null) return (false, "Không tìm thấy nhóm quyền.", 0);
                group.Code = codeUpper;
                group.Name = dto.Name.Trim();
                group.Description = dto.Description?.Trim();
                group.IsActive = dto.IsActive;
                _unitOfWork.PermissionGroups.Update(group);
            }
            else
            {
                group = new PermissionGroup
                {
                    Code = codeUpper,
                    Name = dto.Name.Trim(),
                    Description = dto.Description?.Trim(),
                    IsSystemDefault = false,
                    IsActive = dto.IsActive
                };
                _unitOfWork.PermissionGroups.Add(group);
            }
            _unitOfWork.Complete();

            // Sync items
            var oldItems = _unitOfWork.PermissionGroupItems.GetAll().Where(i => i.GroupId == group.Id).ToList();
            foreach (var old in oldItems)
            {
                _unitOfWork.PermissionGroupItems.Remove(old);
            }

            var delSet = (dto.DelegatablePermissionIds ?? new List<int>()).ToHashSet();
            foreach (var pid in (dto.PermissionIds ?? new List<int>()).Distinct())
            {
                _unitOfWork.PermissionGroupItems.Add(new PermissionGroupItem
                {
                    GroupId = group.Id,
                    PermissionId = pid,
                    CanDelegate = delSet.Contains(pid)
                });
            }

            LogAudit(actorUserId, null, "SAVE_PERMISSION_GROUP", $"Lưu nhóm quyền '{group.Name}' ({group.Code}) với {(dto.PermissionIds?.Count ?? 0)} quyền.");
            _unitOfWork.Complete();

            return (true, "Đã lưu cấu hình Nhóm quyền thành công!", group.Id);
        }

        private bool IsActiveInternalStaff(int userId)
        {
            var u = _unitOfWork.Users.GetById(userId);
            return u != null && !u.IsDeleted && string.Equals(u.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase)
                && u.IsInternalStaff && string.Equals(u.Role, "ADMIN", StringComparison.OrdinalIgnoreCase);
        }

        public (bool Success, string Message) AssignStaffGroups(int actorUserId, int staffUserId, List<int> groupIds)
        {
            var staff = _unitOfWork.Users.GetById(staffUserId);
            if (staff == null || staff.IsDeleted || !staff.IsInternalStaff) return (false, "Không tìm thấy nhân viên nội bộ.");
            if (staff.IsSuperAdmin) return (false, "Không thể chỉnh sửa phân quyền của Super Admin.");

            var validGroupIds = _unitOfWork.PermissionGroups.GetAll().Select(g => g.Id).ToHashSet();
            var cleanGroupIds = (groupIds ?? new List<int>()).Where(id => validGroupIds.Contains(id)).Distinct().ToList();

            var old = _unitOfWork.StaffPermissionGroups.GetAll().Where(x => x.StaffUserId == staffUserId).ToList();
            foreach (var item in old)
            {
                _unitOfWork.StaffPermissionGroups.Remove(item);
            }

            foreach (var gid in cleanGroupIds)
            {
                _unitOfWork.StaffPermissionGroups.Add(new StaffPermissionGroup
                {
                    StaffUserId = staffUserId,
                    GroupId = gid,
                    AssignedByUserId = actorUserId
                });
            }

            LogAudit(actorUserId, staffUserId, "ASSIGN_STAFF_GROUPS", $"Cập nhật {cleanGroupIds.Count} nhóm quyền cho {staff.Email}.");
            _unitOfWork.Complete();

            // Thu hồi dây chuyền các quyền ủy quyền mà nhân viên không còn quyền CanDelegate nữa
            CascadeRevokeInvalidDelegations(staffUserId);
            return (true, "Đã cập nhật Nhóm quyền cho nhân viên.");
        }

        public (bool Success, string Message) SaveStaffPermissions(int actorUserId, int staffUserId, List<int> groupIds, List<int> directPermissionIds, List<int> delegatablePermissionIds)
        {
            var staff = _unitOfWork.Users.GetById(staffUserId);
            if (staff == null || staff.IsDeleted || !staff.IsInternalStaff) return (false, "Không tìm thấy nhân viên nội bộ.");
            if (staff.IsSuperAdmin) return (false, "Không thể chỉnh sửa phân quyền của Super Admin.");

            var validGroupIds = _unitOfWork.PermissionGroups.GetAll().Select(g => g.Id).ToHashSet();
            var validPermIds = _unitOfWork.Permissions.GetAll().Select(p => p.Id).ToHashSet();
            var cleanGroupIds = (groupIds ?? new List<int>()).Where(id => validGroupIds.Contains(id)).Distinct().ToList();

            // 1. Sync Nhóm quyền
            var oldGroups = _unitOfWork.StaffPermissionGroups.GetAll().Where(x => x.StaffUserId == staffUserId).ToList();
            foreach (var item in oldGroups)
            {
                _unitOfWork.StaffPermissionGroups.Remove(item);
            }

            foreach (var gid in cleanGroupIds)
            {
                _unitOfWork.StaffPermissionGroups.Add(new StaffPermissionGroup
                {
                    StaffUserId = staffUserId,
                    GroupId = gid,
                    AssignedByUserId = actorUserId
                });
            }

            // 2. Sync Quyền lẻ trực tiếp (giữ nguyên các bản ghi DELEGATED do đồng nghiệp ủy quyền)
            var targetPermIds = (directPermissionIds ?? new List<int>()).Where(id => validPermIds.Contains(id)).Distinct().ToHashSet();
            var delegatableSet = (delegatablePermissionIds ?? new List<int>()).Where(id => validPermIds.Contains(id)).ToHashSet();

            var activeDirects = _unitOfWork.StaffDirectPermissions.GetAll()
                .Where(d => d.StaffUserId == staffUserId && d.SourceType != "DELEGATED" && d.IsActive)
                .ToList();

            foreach (var existing in activeDirects)
            {
                if (!targetPermIds.Contains(existing.PermissionId))
                {
                    existing.IsActive = false;
                    _unitOfWork.StaffDirectPermissions.Update(existing);
                }
                else
                {
                    existing.CanDelegate = delegatableSet.Contains(existing.PermissionId);
                    _unitOfWork.StaffDirectPermissions.Update(existing);
                    targetPermIds.Remove(existing.PermissionId);
                }
            }

            foreach (var newPid in targetPermIds)
            {
                _unitOfWork.StaffDirectPermissions.Add(new StaffDirectPermission
                {
                    StaffUserId = staffUserId,
                    PermissionId = newPid,
                    CanDelegate = delegatableSet.Contains(newPid),
                    SourceType = "ADMIN_GRANTED",
                    GrantedByUserId = actorUserId,
                    IsActive = true
                });
            }

            LogAudit(actorUserId, staffUserId, "SAVE_STAFF_PERMISSIONS", $"Cập nhật phân quyền cho {staff.Email} ({groupIds?.Count ?? 0} nhóm, {directPermissionIds?.Count ?? 0} quyền lẻ).");
            _unitOfWork.Complete();

            // Thu hồi dây chuyền nếu nhân viên mất quyền hoặc bị tắt CanDelegate
            CascadeRevokeInvalidDelegations(staffUserId);
            return (true, "Đã lưu thay đổi phân quyền cho nhân viên thành công!");
        }

        public (bool Success, string Message) GrantDirectPermission(int actorUserId, int staffUserId, int permissionId, bool canDelegate, int? durationDays)
        {
            var staff = _unitOfWork.Users.GetById(staffUserId);
            var perm = _unitOfWork.Permissions.GetById(permissionId);
            if (staff == null || !staff.IsInternalStaff || perm == null)
            {
                return (false, "Nhân viên hoặc quyền không hợp lệ.");
            }

            var existing = _unitOfWork.StaffDirectPermissions.GetAll()
                .FirstOrDefault(d => d.StaffUserId == staffUserId && d.PermissionId == permissionId && d.SourceType != "DELEGATED" && d.IsActive);

            DateTime? expiresAt = durationDays.HasValue && durationDays.Value > 0 ? DateTime.Now.AddDays(durationDays.Value) : (DateTime?)null;

            if (existing != null)
            {
                existing.CanDelegate = canDelegate;
                existing.ExpiresAt = expiresAt;
                existing.GrantedByUserId = actorUserId;
                _unitOfWork.StaffDirectPermissions.Update(existing);
            }
            else
            {
                _unitOfWork.StaffDirectPermissions.Add(new StaffDirectPermission
                {
                    StaffUserId = staffUserId,
                    PermissionId = permissionId,
                    CanDelegate = canDelegate,
                    SourceType = "ADMIN_GRANTED",
                    GrantedByUserId = actorUserId,
                    ExpiresAt = expiresAt,
                    IsActive = true
                });
            }

            LogAudit(actorUserId, staffUserId, "GRANT_DIRECT_PERMISSION", $"Cấp quyền {perm.Code} (CanDelegate={canDelegate}) cho {staff.Email}.");
            _unitOfWork.Complete();

            if (!canDelegate)
            {
                CascadeRevokeInvalidDelegations(staffUserId, permissionId);
            }

            return (true, $"Đã cấp quyền '{perm.Name}' thành công.");
        }

        public (bool Success, string Message) ToggleDirectPermissionDelegate(int actorUserId, int directPermissionId)
        {
            var dp = _unitOfWork.StaffDirectPermissions.GetById(directPermissionId);
            if (dp == null || !dp.IsActive) return (false, "Không tìm thấy quyền.");
            if (dp.SourceType == "DELEGATED") return (false, "Quyền được ủy quyền không thể bật chia sẻ tiếp (Anti-Re-delegation).");

            dp.CanDelegate = !dp.CanDelegate;
            _unitOfWork.StaffDirectPermissions.Update(dp);
            LogAudit(actorUserId, dp.StaffUserId, "TOGGLE_CAN_DELEGATE", $"Đặt CanDelegate={dp.CanDelegate} cho quyền ID #{dp.PermissionId}.");
            _unitOfWork.Complete();

            if (!dp.CanDelegate)
            {
                CascadeRevokeInvalidDelegations(dp.StaffUserId, dp.PermissionId);
            }

            return (true, dp.CanDelegate ? "Đã bật quyền ủy quyền cho nhân viên." : "Đã tắt quyền ủy quyền và thu hồi dây chuyền các quyền đã chia sẻ.");
        }

        public (bool Success, string Message) RevokeDirectPermission(int actorUserId, int directPermissionId)
        {
            var dp = _unitOfWork.StaffDirectPermissions.GetById(directPermissionId);
            if (dp == null) return (false, "Không tìm thấy bản ghi quyền.");

            dp.IsActive = false;
            _unitOfWork.StaffDirectPermissions.Update(dp);
            LogAudit(actorUserId, dp.StaffUserId, "REVOKE_DIRECT_PERMISSION", $"Thu hồi quyền ID #{dp.PermissionId} (Record #{dp.Id}).");
            _unitOfWork.Complete();

            // Thu hồi dây chuyền
            CascadeRevokeInvalidDelegations(dp.StaffUserId, dp.PermissionId);
            return (true, "Đã thu hồi quyền và các ủy quyền liên quan (nếu có).");
        }

        public List<DelegationItemDto> GetMyDelegations(int delegatorUserId)
        {
            var list = _unitOfWork.StaffDirectPermissions.GetAll()
                .Where(d => d.SourceType == "DELEGATED" && d.GrantedByUserId == delegatorUserId)
                .OrderByDescending(d => d.CreatedAt)
                .ToList();

            var userIds = list.Select(d => d.StaffUserId).Distinct().ToList();
            var users = _unitOfWork.Users.GetAll().Where(u => userIds.Contains(u.Id)).ToDictionary(u => u.Id, u => u.Email);
            var profiles = _unitOfWork.InternalStaffProfiles.GetAll().Where(p => userIds.Contains(p.UserId)).ToDictionary(p => p.UserId, p => p.FullName);
            var perms = _unitOfWork.Permissions.GetAll().ToDictionary(p => p.Id, p => p);

            return list.Select(d => new DelegationItemDto
            {
                Id = d.Id,
                TargetUserId = d.StaffUserId,
                TargetName = profiles.ContainsKey(d.StaffUserId) ? profiles[d.StaffUserId] : "Nhân viên",
                TargetEmail = users.ContainsKey(d.StaffUserId) ? users[d.StaffUserId] : "",
                PermissionId = d.PermissionId,
                PermissionCode = perms.ContainsKey(d.PermissionId) ? perms[d.PermissionId].Code : "",
                PermissionName = perms.ContainsKey(d.PermissionId) ? perms[d.PermissionId].Name : "",
                ExpiresAt = d.ExpiresAt,
                IsActive = d.IsActive && (!d.ExpiresAt.HasValue || d.ExpiresAt.Value > DateTime.Now),
                CreatedAt = d.CreatedAt
            }).ToList();
        }

        public (bool Success, string Message) DelegatePermission(int delegatorUserId, int targetStaffUserId, int permissionId, int? durationDays)
        {
            if (!IsActiveInternalStaff(delegatorUserId))
            {
                return (false, "Tài khoản của bạn đã bị khóa hoặc không còn quyền thực hiện ủy quyền.");
            }

            if (delegatorUserId == targetStaffUserId)
            {
                return (false, "Không thể tự ủy quyền cho chính mình.");
            }

            if (durationDays.HasValue && (durationDays.Value < 1 || durationDays.Value > 365))
            {
                return (false, "Thời hạn ủy quyền phải từ 1 đến 365 ngày (hoặc để trống nếu vô thời hạn).");
            }

            var perm = _unitOfWork.Permissions.GetById(permissionId);
            var targetUser = _unitOfWork.Users.GetById(targetStaffUserId);
            if (perm == null || targetUser == null || !targetUser.IsInternalStaff || targetUser.IsDeleted || !string.Equals(targetUser.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Nhân viên nhận hoặc quyền không hợp lệ.");
            }

            var delegatorEffective = GetEffectivePermissions(delegatorUserId);
            if (!delegatorEffective.IsSuperAdmin && !delegatorEffective.DelegatableCodes.Contains(perm.Code))
            {
                return (false, "Bạn không sở hữu quyền này hoặc không được phép ủy quyền (CanDelegate = false).");
            }

            var sourceDirect = _unitOfWork.StaffDirectPermissions.GetAll()
                .FirstOrDefault(d => d.StaffUserId == delegatorUserId && d.PermissionId == permissionId && d.SourceType != "DELEGATED" && d.IsActive);

            DateTime? expiresAt = durationDays.HasValue && durationDays.Value > 0 ? DateTime.Now.AddDays(durationDays.Value) : (DateTime?)null;

            // Nguyên tắc 2: Ủy quyền cho nhân viên khác luôn ép CanDelegate = false (chỉ được dùng quyền, không được ủy quyền tiếp)
            var existingDelegation = _unitOfWork.StaffDirectPermissions.GetAll()
                .FirstOrDefault(d => d.StaffUserId == targetStaffUserId && d.PermissionId == permissionId && d.SourceType == "DELEGATED" && d.GrantedByUserId == delegatorUserId && d.IsActive);

            if (existingDelegation != null)
            {
                existingDelegation.ExpiresAt = expiresAt;
                existingDelegation.CanDelegate = false;
                _unitOfWork.StaffDirectPermissions.Update(existingDelegation);
            }
            else
            {
                _unitOfWork.StaffDirectPermissions.Add(new StaffDirectPermission
                {
                    StaffUserId = targetStaffUserId,
                    PermissionId = permissionId,
                    CanDelegate = false, // Anti-Re-delegation
                    SourceType = "DELEGATED",
                    GrantedByUserId = delegatorUserId,
                    ParentDelegationId = sourceDirect?.Id,
                    ExpiresAt = expiresAt,
                    IsActive = true
                });
            }

            LogAudit(delegatorUserId, targetStaffUserId, "DELEGATE_PERMISSION", $"Ủy quyền {perm.Code} cho {targetUser.Email} (Hạn: {expiresAt?.ToString("dd/MM/yyyy") ?? "Vô thời hạn"}).");
            _unitOfWork.Complete();
            return (true, $"Đã ủy quyền '{perm.Name}' cho {targetUser.Email} (người nhận chỉ được sử dụng quyền, không được ủy quyền tiếp).");
        }

        public (bool Success, string Message) RevokeDelegation(int actorUserId, int delegationId)
        {
            if (!IsActiveInternalStaff(actorUserId))
            {
                return (false, "Tài khoản của bạn đã bị khóa hoặc không còn hoạt động.");
            }

            var del = _unitOfWork.StaffDirectPermissions.GetById(delegationId);
            if (del == null || del.SourceType != "DELEGATED") return (false, "Không tìm thấy bản ghi ủy quyền.");

            var actor = _unitOfWork.Users.GetById(actorUserId);
            if (del.GrantedByUserId != actorUserId && actor?.IsSuperAdmin != true)
            {
                return (false, "Bạn không có quyền thu hồi ủy quyền này.");
            }

            del.IsActive = false;
            _unitOfWork.StaffDirectPermissions.Update(del);
            LogAudit(actorUserId, del.StaffUserId, "REVOKE_DELEGATION", $"Thu hồi ủy quyền ID #{del.Id} (Permission #{del.PermissionId}).");
            _unitOfWork.Complete();
            return (true, "Đã thu hồi ủy quyền thành công.");
        }

        public List<PermissionRequestItemDto> GetPermissionRequests(int? requesterUserId = null)
        {
            var query = _unitOfWork.PermissionRequests.GetAll();
            if (requesterUserId.HasValue)
            {
                query = query.Where(r => r.RequesterUserId == requesterUserId.Value);
            }

            var list = query.OrderByDescending(r => r.CreatedAt).ToList();
            var userIds = list.Select(r => r.RequesterUserId).Distinct().ToList();
            var users = _unitOfWork.Users.GetAll().Where(u => userIds.Contains(u.Id)).ToDictionary(u => u.Id, u => u.Email);
            var profiles = _unitOfWork.InternalStaffProfiles.GetAll().Where(p => userIds.Contains(p.UserId)).ToDictionary(p => p.UserId, p => p.FullName);
            var perms = _unitOfWork.Permissions.GetAll().ToDictionary(p => p.Id, p => p);

            return list.Select(r => new PermissionRequestItemDto
            {
                Id = r.Id,
                BatchCode = r.BatchCode,
                RequesterUserId = r.RequesterUserId,
                RequesterName = profiles.ContainsKey(r.RequesterUserId) ? profiles[r.RequesterUserId] : "Nhân viên",
                RequesterEmail = users.ContainsKey(r.RequesterUserId) ? users[r.RequesterUserId] : "",
                PermissionId = r.PermissionId,
                ModuleGroup = perms.ContainsKey(r.PermissionId) ? perms[r.PermissionId].ModuleGroup : "",
                PermissionCode = perms.ContainsKey(r.PermissionId) ? perms[r.PermissionId].Code : "",
                PermissionName = perms.ContainsKey(r.PermissionId) ? perms[r.PermissionId].Name : "",
                RequestReason = r.RequestReason,
                RequestCanDelegate = r.RequestCanDelegate,
                RequestedDays = r.RequestedDays,
                Status = r.Status,
                ReviewNote = r.ReviewNote,
                ReviewedAt = r.ReviewedAt,
                CreatedAt = r.CreatedAt
            }).ToList();
        }

        private List<PermissionRequestBatchDto> GroupRequestsToBatches(List<PermissionRequestItemDto> items)
        {
            return items
                .GroupBy(i => !string.IsNullOrWhiteSpace(i.BatchCode) ? i.BatchCode : $"SINGLE_{i.Id}")
                .Select(g =>
                {
                    var ordered = g.OrderBy(x => x.ModuleGroup).ThenBy(x => x.PermissionName).ToList();
                    var first = ordered.OrderBy(x => x.Id).First();
                    int total = ordered.Count;
                    int approved = ordered.Count(x => x.Status == "APPROVED");
                    int rejected = ordered.Count(x => x.Status == "REJECTED");
                    int pending = ordered.Count(x => x.Status == "PENDING");

                    string overall = pending == total ? "PENDING"
                        : approved == total ? "APPROVED"
                        : rejected == total ? "REJECTED"
                        : "PARTIAL";

                    return new PermissionRequestBatchDto
                    {
                        Id = first.Id,
                        BatchCode = !string.IsNullOrWhiteSpace(first.BatchCode) ? first.BatchCode : $"REQ-{first.Id}",
                        RequesterUserId = first.RequesterUserId,
                        RequesterName = first.RequesterName,
                        RequesterEmail = first.RequesterEmail,
                        RequestReason = first.RequestReason,
                        RequestedDays = first.RequestedDays,
                        OverallStatus = overall,
                        TotalCount = total,
                        ApprovedCount = approved,
                        RejectedCount = rejected,
                        PendingCount = pending,
                        ReviewNote = ordered.Select(x => x.ReviewNote).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)),
                        ReviewedAt = ordered.Where(x => x.ReviewedAt.HasValue).Select(x => x.ReviewedAt).Max(),
                        CreatedAt = first.CreatedAt,
                        Items = ordered
                    };
                })
                .OrderByDescending(b => b.CreatedAt)
                .ToList();
        }

        public List<PermissionRequestBatchDto> GetPermissionRequestBatches(int? requesterUserId = null)
        {
            var items = GetPermissionRequests(requesterUserId);
            return GroupRequestsToBatches(items);
        }

        public PermissionRequestBatchDto GetPermissionRequestBatchDetail(int anchorRequestId)
        {
            var anchor = _unitOfWork.PermissionRequests.GetById(anchorRequestId);
            if (anchor == null) return null;

            var allForUser = GetPermissionRequests(anchor.RequesterUserId);
            if (!string.IsNullOrWhiteSpace(anchor.BatchCode))
            {
                var matched = allForUser.Where(i => i.BatchCode == anchor.BatchCode).ToList();
                return GroupRequestsToBatches(matched).FirstOrDefault();
            }

            var single = allForUser.Where(i => i.Id == anchor.Id).ToList();
            return GroupRequestsToBatches(single).FirstOrDefault();
        }

        public (bool Success, string Message) SubmitPermissionRequest(int requesterUserId, int permissionId, string reason, bool requestCanDelegate, int? requestedDays)
        {
            if (!IsActiveInternalStaff(requesterUserId))
            {
                return (false, "Tài khoản của bạn đã bị khóa hoặc không còn hoạt động.");
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                return (false, "Vui lòng nhập lý do xin cấp quyền.");
            }

            if (reason.Trim().Length > 500)
            {
                return (false, "Lý do xin cấp quyền không được vượt quá 500 ký tự.");
            }

            if (requestedDays.HasValue && (requestedDays.Value < 1 || requestedDays.Value > 365))
            {
                return (false, "Số ngày cần quyền phải từ 1 đến 365 ngày.");
            }

            var perm = _unitOfWork.Permissions.GetById(permissionId);
            if (perm == null) return (false, "Quyền không tồn tại.");

            bool alreadyPending = _unitOfWork.PermissionRequests.GetAll()
                .Any(r => r.RequesterUserId == requesterUserId && r.PermissionId == permissionId && r.Status == "PENDING");
            if (alreadyPending)
            {
                return (false, "Bạn đã có một yêu cầu chờ duyệt cho quyền này.");
            }

            _unitOfWork.PermissionRequests.Add(new PermissionRequest
            {
                RequesterUserId = requesterUserId,
                PermissionId = permissionId,
                RequestReason = reason.Trim(),
                RequestCanDelegate = requestCanDelegate,
                RequestedDays = requestedDays,
                Status = "PENDING"
            });

            LogAudit(requesterUserId, null, "SUBMIT_PERMISSION_REQUEST", $"Gửi yêu cầu xin quyền {perm.Code} (CanDelegate={requestCanDelegate}).");
            _unitOfWork.Complete();
            return (true, $"Đã gửi yêu cầu xin cấp quyền '{perm.Name}' tới Admin.");
        }

        public (bool Success, string Message) SubmitPermissionRequestBatch(int requesterUserId, List<int> permissionIds, List<int> delegatablePermissionIds, string reason, int? requestedDays)
        {
            if (!IsActiveInternalStaff(requesterUserId))
            {
                return (false, "Tài khoản của bạn đã bị khóa hoặc không còn hoạt động.");
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                return (false, "Vui lòng nhập lý do xin cấp quyền.");
            }

            if (reason.Trim().Length > 500)
            {
                return (false, "Lý do xin cấp quyền không được vượt quá 500 ký tự.");
            }

            if (requestedDays.HasValue && (requestedDays.Value < 1 || requestedDays.Value > 365))
            {
                return (false, "Số ngày cần quyền phải từ 1 đến 365 ngày.");
            }

            var delegateSet = (delegatablePermissionIds ?? new List<int>()).Where(id => id > 0).ToHashSet();
            var requestedIds = (permissionIds ?? new List<int>()).Union(delegateSet).Where(id => id > 0).Distinct().ToList();
            if (!requestedIds.Any())
            {
                return (false, "Vui lòng chọn ít nhất 1 quyền cần xin cấp.");
            }

            var existingPerms = _unitOfWork.Permissions.GetAll()
                .Where(p => requestedIds.Contains(p.Id))
                .ToDictionary(p => p.Id, p => p);

            var pendingPermIds = _unitOfWork.PermissionRequests.GetAll()
                .Where(r => r.RequesterUserId == requesterUserId && r.Status == "PENDING")
                .Select(r => r.PermissionId)
                .ToHashSet();

            var toInsert = requestedIds
                .Where(id => existingPerms.ContainsKey(id) && !pendingPermIds.Contains(id))
                .ToList();

            if (!toInsert.Any())
            {
                return (false, "Các quyền bạn chọn đều đang có yêu cầu chờ duyệt trước đó.");
            }

            string batchCode = $"PR-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant()}";
            var now = DateTime.Now;
            foreach (var pid in toInsert)
            {
                _unitOfWork.PermissionRequests.Add(new PermissionRequest
                {
                    BatchCode = batchCode,
                    RequesterUserId = requesterUserId,
                    PermissionId = pid,
                    RequestReason = reason.Trim(),
                    RequestCanDelegate = delegateSet.Contains(pid),
                    RequestedDays = requestedDays,
                    Status = "PENDING",
                    CreatedAt = now
                });
            }

            var codes = string.Join(", ", toInsert.Select(id => existingPerms[id].Code));
            LogAudit(requesterUserId, null, "SUBMIT_PERMISSION_BATCH", $"Gửi phiếu {batchCode} xin {toInsert.Count} quyền: {codes}");
            _unitOfWork.Complete();

            int skipped = requestedIds.Count - toInsert.Count;
            string msg = skipped > 0
                ? $"Đã gửi 1 phiếu yêu cầu gồm {toInsert.Count} quyền tới Admin (bỏ qua {skipped} quyền đang chờ duyệt trước đó)."
                : $"Đã gửi phiếu yêu cầu ({toInsert.Count} quyền) tới Admin xét duyệt.";
            return (true, msg);
        }

        public (bool Success, string Message) ReviewPermissionRequest(int reviewerUserId, int requestId, bool approve, bool grantCanDelegate, int? grantDays, string reviewNote)
        {
            if (!IsActiveInternalStaff(reviewerUserId))
            {
                return (false, "Tài khoản của bạn đã bị khóa hoặc không còn hoạt động.");
            }

            var req = _unitOfWork.PermissionRequests.GetById(requestId);
            if (req == null || req.Status != "PENDING")
            {
                return (false, "Yêu cầu không tồn tại hoặc đã được xử lý.");
            }

            var reviewer = _unitOfWork.Users.GetById(reviewerUserId);
            if (reviewerUserId == req.RequesterUserId && reviewer?.IsSuperAdmin != true)
            {
                return (false, "Bạn không thể tự phê duyệt yêu cầu cấp quyền của chính mình.");
            }

            if (grantDays.HasValue && (grantDays.Value < 1 || grantDays.Value > 365))
            {
                return (false, "Số ngày cấp phải từ 1 đến 365 ngày.");
            }

            if (!string.IsNullOrEmpty(reviewNote) && reviewNote.Trim().Length > 500)
            {
                return (false, "Ghi chú phản hồi không được vượt quá 500 ký tự.");
            }

            req.Status = approve ? "APPROVED" : "REJECTED";
            req.ReviewedByUserId = reviewerUserId;
            req.ReviewNote = reviewNote?.Trim();
            req.ReviewedAt = DateTime.Now;
            _unitOfWork.PermissionRequests.Update(req);

            if (approve)
            {
                DateTime? expiresAt = grantDays.HasValue && grantDays.Value > 0 ? DateTime.Now.AddDays(grantDays.Value) : (DateTime?)null;
                _unitOfWork.StaffDirectPermissions.Add(new StaffDirectPermission
                {
                    StaffUserId = req.RequesterUserId,
                    PermissionId = req.PermissionId,
                    CanDelegate = grantCanDelegate,
                    SourceType = "REQUEST_APPROVED",
                    GrantedByUserId = reviewerUserId,
                    ExpiresAt = expiresAt,
                    IsActive = true
                });
            }

            LogAudit(reviewerUserId, req.RequesterUserId, approve ? "APPROVE_PERMISSION_REQUEST" : "REJECT_PERMISSION_REQUEST",
                $"Xử lý yêu cầu quyền ID #{req.Id} -> {req.Status}");
            _unitOfWork.Complete();
            return (true, approve ? "Đã phê duyệt và cấp quyền cho nhân viên." : "Đã từ chối yêu cầu cấp quyền.");
        }

        public (bool Success, string Message) ReviewPermissionRequestBatch(int reviewerUserId, int anchorRequestId, List<int> approvedItemIds, List<int> grantDelegateItemIds, int? grantDays, string reviewNote)
        {
            if (!IsActiveInternalStaff(reviewerUserId))
            {
                return (false, "Tài khoản của bạn đã bị khóa hoặc không còn hoạt động.");
            }

            var anchor = _unitOfWork.PermissionRequests.GetById(anchorRequestId);
            if (anchor == null)
            {
                return (false, "Phiếu yêu cầu không tồn tại.");
            }

            var reviewer = _unitOfWork.Users.GetById(reviewerUserId);
            if (reviewerUserId == anchor.RequesterUserId && reviewer?.IsSuperAdmin != true)
            {
                return (false, "Bạn không thể tự phê duyệt phiếu yêu cầu cấp quyền của chính mình.");
            }

            if (grantDays.HasValue && (grantDays.Value < 1 || grantDays.Value > 365))
            {
                return (false, "Số ngày cấp phải từ 1 đến 365 ngày.");
            }

            if (!string.IsNullOrEmpty(reviewNote) && reviewNote.Trim().Length > 500)
            {
                return (false, "Ghi chú phản hồi không được vượt quá 500 ký tự.");
            }

            var batchItems = !string.IsNullOrWhiteSpace(anchor.BatchCode)
                ? _unitOfWork.PermissionRequests.GetAll().Where(r => r.BatchCode == anchor.BatchCode && r.Status == "PENDING").ToList()
                : _unitOfWork.PermissionRequests.GetAll().Where(r => r.Id == anchor.Id && r.Status == "PENDING").ToList();

            if (!batchItems.Any())
            {
                return (false, "Tất cả quyền trong phiếu này đã được xử lý trước đó.");
            }

            var approvedSet = (approvedItemIds ?? new List<int>()).ToHashSet();
            var delegateSet = (grantDelegateItemIds ?? new List<int>()).ToHashSet();
            var now = DateTime.Now;
            DateTime? expiresAt = grantDays.HasValue && grantDays.Value > 0 ? now.AddDays(grantDays.Value) : (DateTime?)null;

            int approvedCount = 0;
            int rejectedCount = 0;

            foreach (var item in batchItems)
            {
                bool isApproved = approvedSet.Contains(item.Id);
                item.Status = isApproved ? "APPROVED" : "REJECTED";
                item.ReviewedByUserId = reviewerUserId;
                item.ReviewNote = reviewNote?.Trim();
                item.ReviewedAt = now;
                _unitOfWork.PermissionRequests.Update(item);

                if (isApproved)
                {
                    approvedCount++;
                    bool canDel = delegateSet.Contains(item.Id);
                    var existingDirect = _unitOfWork.StaffDirectPermissions.GetAll()
                        .FirstOrDefault(d => d.StaffUserId == item.RequesterUserId && d.PermissionId == item.PermissionId && d.IsActive && d.SourceType != "DELEGATED");

                    if (existingDirect != null)
                    {
                        if (canDel) existingDirect.CanDelegate = true;
                        if (expiresAt.HasValue) existingDirect.ExpiresAt = expiresAt;
                        _unitOfWork.StaffDirectPermissions.Update(existingDirect);
                    }
                    else
                    {
                        _unitOfWork.StaffDirectPermissions.Add(new StaffDirectPermission
                        {
                            StaffUserId = item.RequesterUserId,
                            PermissionId = item.PermissionId,
                            CanDelegate = canDel,
                            SourceType = "REQUEST_APPROVED",
                            GrantedByUserId = reviewerUserId,
                            ExpiresAt = expiresAt,
                            IsActive = true
                        });
                    }
                }
                else
                {
                    rejectedCount++;
                }
            }

            LogAudit(reviewerUserId, anchor.RequesterUserId, "REVIEW_PERMISSION_BATCH",
                $"Xét duyệt phiếu {(anchor.BatchCode ?? $"#{anchor.Id}")}: Duyệt {approvedCount}, Từ chối {rejectedCount}.");
            _unitOfWork.Complete();

            return (true, $"Đã xử lý phiếu yêu cầu: Phê duyệt {approvedCount} quyền, Từ chối {rejectedCount} quyền.");
        }

        private void CascadeRevokeInvalidDelegations(int delegatorUserId, int? specificPermissionId = null)
        {
            var effective = GetEffectivePermissions(delegatorUserId);
            var permsById = _unitOfWork.Permissions.GetAll().ToDictionary(p => p.Id, p => p.Code);

            var activeDelegations = _unitOfWork.StaffDirectPermissions.GetAll()
                .Where(d => d.SourceType == "DELEGATED" && d.GrantedByUserId == delegatorUserId && d.IsActive)
                .ToList();

            bool changed = false;
            foreach (var del in activeDelegations)
            {
                if (specificPermissionId.HasValue && del.PermissionId != specificPermissionId.Value) continue;
                string code = permsById.ContainsKey(del.PermissionId) ? permsById[del.PermissionId] : "";
                if (!effective.IsSuperAdmin && !effective.DelegatableCodes.Contains(code))
                {
                    del.IsActive = false;
                    _unitOfWork.StaffDirectPermissions.Update(del);
                    LogAudit(delegatorUserId, del.StaffUserId, "CASCADE_REVOKE_DELEGATION", $"Tự động thu hồi dây chuyền quyền {code} do người ủy quyền bị mất quyền/tắt CanDelegate.");
                    changed = true;
                }
            }
            if (changed) _unitOfWork.Complete();
        }

        private void LogAudit(int actorUserId, int? targetUserId, string actionType, string detail)
        {
            _unitOfWork.StaffAuditLogs.Add(new StaffAuditLog
            {
                ActorUserId = actorUserId,
                TargetUserId = targetUserId,
                ActionType = actionType,
                Detail = detail
            });
        }
    }
}
