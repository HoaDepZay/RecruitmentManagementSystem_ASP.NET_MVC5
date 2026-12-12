using System;
using System.Collections.Generic;
using System.Linq;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public interface ISubscriptionService
    {
        List<SubscriptionPlanDto> GetAllPlans(bool includeInactive = false);
        ServiceResult<int> SavePlan(SaveSubscriptionPlanDto dto);
        ServiceResult<bool> TogglePlanActive(int planId);

        CompanySubscriptionDto GetActiveSubscription(int companyId);
        List<CompanySubscriptionDto> GetAllCompanySubscriptions(string status = null, string search = null);
        List<SubscriptionTransactionDto> GetTransactions(int? companyId = null, string status = null);
        List<JobBoostLogDto> GetCompanyBoostLogs(int companyId);
        SubscriptionRevenueSummaryDto GetRevenueSummary();

        /// <summary>NTD tạo yêu cầu nâng cấp/mua gói qua chuyển khoản VietQR.</summary>
        ServiceResult<int> RequestUpgradeSubscription(int companyId, int planId, string proofImageUrl, string transactionCode);

        /// <summary>Admin duyệt giao dịch hoặc cấp trực tiếp gói cho Doanh nghiệp.</summary>
        ServiceResult<bool> ApproveTransaction(int transactionId, int adminUserId, string note = null);
        ServiceResult<bool> RejectTransaction(int transactionId, int adminUserId, string note = null);
        ServiceResult<bool> GrantSubscriptionToCompany(int companyId, int planId, int adminUserId, int? customDays = null, int? bonusBoosts = null, string note = null);
        ServiceResult<bool> CancelCompanySubscription(int subscriptionId, int adminUserId);

        /// <summary>NTD dùng 1 lượt Đẩy Top để đưa Job lên Section SEARCH_JOB_TOP & HOME_BEST_JOBS.</summary>
        ServiceResult<DateTime> BoostJob(int companyId, int jobId, int userId);

        /// <summary>Quét hết hạn các gói quá hạn EndDate.</summary>
        int ExpireOutdatedSubscriptions();
    }

    public class SubscriptionService : ISubscriptionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurationService _curationService;
        private static readonly object _boostLock = new object();

        public SubscriptionService(IUnitOfWork unitOfWork, ICurationService curationService)
        {
            _unitOfWork = unitOfWork;
            _curationService = curationService;
        }

        public List<SubscriptionPlanDto> GetAllPlans(bool includeInactive = false)
        {
            var now = DateTime.Now;
            var plans = _unitOfWork.SubscriptionPlans.GetAll()
                .Where(p => includeInactive || p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ThenBy(p => p.PriceMonthly)
                .ToList();

            var activeSubCounts = _unitOfWork.CompanySubscriptions.GetAll()
                .Where(s => s.Status == "ACTIVE" && s.EndDate >= now)
                .GroupBy(s => s.PlanId)
                .ToDictionary(g => g.Key, g => g.Count());

            return plans.Select(p => new SubscriptionPlanDto
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                Description = p.Description,
                PriceMonthly = p.PriceMonthly,
                DurationDays = p.DurationDays,
                MaxActiveJobs = p.MaxActiveJobs,
                BoostCreditsPerCycle = p.BoostCreditsPerCycle,
                BoostDurationDays = p.BoostDurationDays,
                FeaturedCompanySlot = p.FeaturedCompanySlot,
                BadgeLabel = p.BadgeLabel,
                IsActive = p.IsActive,
                DisplayOrder = p.DisplayOrder,
                ActiveSubscribersCount = activeSubCounts.ContainsKey(p.Id) ? activeSubCounts[p.Id] : 0
            }).ToList();
        }

        public ServiceResult<int> SavePlan(SaveSubscriptionPlanDto dto)
        {
            var normalizedCode = dto.Code.Trim().ToUpperInvariant();
            if (dto.Id > 0)
            {
                var plan = _unitOfWork.SubscriptionPlans.GetById(dto.Id);
                if (plan == null) return ServiceResult<int>.Fail("Không tìm thấy gói dịch vụ.");

                bool dup = _unitOfWork.SubscriptionPlans.GetAll().Any(p => p.Id != dto.Id && p.Code == normalizedCode);
                if (dup) return ServiceResult<int>.Fail($"Mã gói '{normalizedCode}' đã tồn tại.");

                plan.Code = normalizedCode;
                plan.Name = dto.Name.Trim();
                plan.Description = dto.Description?.Trim();
                plan.PriceMonthly = dto.PriceMonthly;
                plan.DurationDays = dto.DurationDays;
                plan.MaxActiveJobs = dto.MaxActiveJobs;
                plan.BoostCreditsPerCycle = dto.BoostCreditsPerCycle;
                plan.BoostDurationDays = dto.BoostDurationDays;
                plan.FeaturedCompanySlot = dto.FeaturedCompanySlot;
                plan.BadgeLabel = string.IsNullOrWhiteSpace(dto.BadgeLabel) ? null : dto.BadgeLabel.Trim();
                plan.IsActive = dto.IsActive;
                plan.DisplayOrder = dto.DisplayOrder;
                _unitOfWork.SubscriptionPlans.Update(plan);
                _unitOfWork.Complete();
                return ServiceResult<int>.Ok(plan.Id, $"Đã cập nhật gói '{plan.Name}'.");
            }
            else
            {
                if (_unitOfWork.SubscriptionPlans.GetAll().Any(p => p.Code == normalizedCode))
                    return ServiceResult<int>.Fail($"Mã gói '{normalizedCode}' đã tồn tại.");

                var plan = new SubscriptionPlan
                {
                    Code = normalizedCode,
                    Name = dto.Name.Trim(),
                    Description = dto.Description?.Trim(),
                    PriceMonthly = dto.PriceMonthly,
                    DurationDays = dto.DurationDays,
                    MaxActiveJobs = dto.MaxActiveJobs,
                    BoostCreditsPerCycle = dto.BoostCreditsPerCycle,
                    BoostDurationDays = dto.BoostDurationDays,
                    FeaturedCompanySlot = dto.FeaturedCompanySlot,
                    BadgeLabel = string.IsNullOrWhiteSpace(dto.BadgeLabel) ? null : dto.BadgeLabel.Trim(),
                    IsActive = dto.IsActive,
                    DisplayOrder = dto.DisplayOrder
                };
                _unitOfWork.SubscriptionPlans.Add(plan);
                _unitOfWork.Complete();
                return ServiceResult<int>.Ok(plan.Id, $"Đã tạo mới gói '{plan.Name}'.");
            }
        }

        public ServiceResult<bool> TogglePlanActive(int planId)
        {
            var plan = _unitOfWork.SubscriptionPlans.GetById(planId);
            if (plan == null) return ServiceResult<bool>.Fail("Không tìm thấy gói dịch vụ.");
            plan.IsActive = !plan.IsActive;
            _unitOfWork.SubscriptionPlans.Update(plan);
            _unitOfWork.Complete();
            return ServiceResult<bool>.Ok(true, plan.IsActive ? $"Đã mở bán gói '{plan.Name}'." : $"Đã tạm ẩn gói '{plan.Name}'.");
        }

        public CompanySubscriptionDto GetActiveSubscription(int companyId)
        {
            var now = DateTime.Now;
            var sub = _unitOfWork.CompanySubscriptions.GetAll()
                .Where(s => s.CompanyId == companyId && s.Status == "ACTIVE" && s.EndDate >= now)
                .OrderByDescending(s => s.EndDate)
                .FirstOrDefault();

            var comp = _unitOfWork.Companies.GetById(companyId);
            if (sub == null)
            {
                var freePlan = _unitOfWork.SubscriptionPlans.GetAll().FirstOrDefault(p => p.Code == "FREE")
                               ?? _unitOfWork.SubscriptionPlans.GetAll().OrderBy(p => p.PriceMonthly).FirstOrDefault();
                if (freePlan == null) return null;

                return new CompanySubscriptionDto
                {
                    Id = 0,
                    CompanyId = companyId,
                    CompanyName = comp?.CompanyName ?? "",
                    TaxCode = comp?.TaxCode ?? "",
                    PlanId = freePlan.Id,
                    PlanCode = freePlan.Code,
                    PlanName = freePlan.Name,
                    PriceMonthly = freePlan.PriceMonthly,
                    MaxActiveJobs = freePlan.MaxActiveJobs,
                    BoostDurationDays = freePlan.BoostDurationDays,
                    FeaturedCompanySlot = freePlan.FeaturedCompanySlot,
                    BadgeLabel = freePlan.BadgeLabel,
                    Status = "ACTIVE",
                    StartDate = comp?.CreatedAt ?? now,
                    EndDate = now.AddYears(10),
                    RemainingBoosts = 0
                };
            }

            var plan = _unitOfWork.SubscriptionPlans.GetById(sub.PlanId);
            return MapSubscription(sub, comp, plan);
        }

        public List<CompanySubscriptionDto> GetAllCompanySubscriptions(string status = null, string search = null)
        {
            var subs = _unitOfWork.CompanySubscriptions.GetAll().OrderByDescending(s => s.CreatedAt).ToList();
            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id, c => c);
            var plans = _unitOfWork.SubscriptionPlans.GetAll().ToDictionary(p => p.Id, p => p);

            var list = subs.Select(s =>
            {
                companies.TryGetValue(s.CompanyId, out var c);
                plans.TryGetValue(s.PlanId, out var p);
                return MapSubscription(s, c, p);
            }).AsEnumerable();

            if (!string.IsNullOrWhiteSpace(status))
                list = list.Where(x => string.Equals(x.Status, status, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                list = list.Where(x =>
                    (!string.IsNullOrEmpty(x.CompanyName) && x.CompanyName.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(x.TaxCode) && x.TaxCode.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(x.PlanName) && x.PlanName.ToLower().Contains(term)));
            }

            return list.ToList();
        }

        public List<SubscriptionTransactionDto> GetTransactions(int? companyId = null, string status = null)
        {
            var txns = _unitOfWork.SubscriptionTransactions.GetAll().OrderByDescending(t => t.CreatedAt).ToList();
            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id, c => c);
            var plans = _unitOfWork.SubscriptionPlans.GetAll().ToDictionary(p => p.Id, p => p);

            var list = txns.Select(t =>
            {
                companies.TryGetValue(t.CompanyId, out var c);
                plans.TryGetValue(t.PlanId, out var p);
                return new SubscriptionTransactionDto
                {
                    Id = t.Id,
                    CompanyId = t.CompanyId,
                    CompanyName = c?.CompanyName ?? $"Company #{t.CompanyId}",
                    PlanId = t.PlanId,
                    PlanName = p?.Name ?? "N/A",
                    PlanCode = p?.Code ?? "",
                    SubscriptionId = t.SubscriptionId,
                    Amount = t.Amount,
                    PaymentMethod = t.PaymentMethod,
                    TransactionCode = t.TransactionCode,
                    Status = t.Status,
                    ProofImageUrl = t.ProofImageUrl,
                    CreatedAt = t.CreatedAt,
                    PaidAt = t.PaidAt
                };
            }).AsEnumerable();

            if (companyId.HasValue) list = list.Where(t => t.CompanyId == companyId.Value);
            if (!string.IsNullOrWhiteSpace(status)) list = list.Where(t => string.Equals(t.Status, status, StringComparison.OrdinalIgnoreCase));
            return list.ToList();
        }

        public List<JobBoostLogDto> GetCompanyBoostLogs(int companyId)
        {
            var logs = _unitOfWork.JobBoostLogs.GetAll()
                .Where(l => l.CompanyId == companyId)
                .OrderByDescending(l => l.CreatedAt)
                .Take(30)
                .ToList();
            var jobs = _unitOfWork.Jobs.GetAll().ToDictionary(j => j.Id, j => j.Title);

            return logs.Select(l => new JobBoostLogDto
            {
                Id = l.Id,
                JobId = l.JobId,
                JobTitle = jobs.ContainsKey(l.JobId) ? jobs[l.JobId] : $"Job #{l.JobId}",
                CreatedAt = l.CreatedAt,
                ExpiresAt = l.ExpiresAt
            }).ToList();
        }

        public SubscriptionRevenueSummaryDto GetRevenueSummary()
        {
            var now = DateTime.Now;
            var monthStart = new DateTime(now.Year, now.Month, 1);

            var paidTxns = _unitOfWork.SubscriptionTransactions.GetAll()
                .Where(t => t.Status == "PAID")
                .ToList();

            var activeSubs = _unitOfWork.CompanySubscriptions.GetAll()
                .Where(s => s.Status == "ACTIVE" && s.EndDate >= now)
                .ToList();
            var freePlanIds = _unitOfWork.SubscriptionPlans.GetAll()
                .Where(p => p.PriceMonthly <= 0)
                .Select(p => p.Id)
                .ToHashSet();

            return new SubscriptionRevenueSummaryDto
            {
                TotalRevenue = paidTxns.Sum(t => t.Amount),
                MonthlyRevenue = paidTxns.Where(t => (t.PaidAt ?? t.CreatedAt) >= monthStart).Sum(t => t.Amount),
                ActivePaidSubscriptions = activeSubs.Count(s => !freePlanIds.Contains(s.PlanId)),
                PendingTransactionsCount = _unitOfWork.SubscriptionTransactions.GetAll().Count(t => t.Status == "PENDING"),
                ActiveBoostedJobsCount = _unitOfWork.JobPlacements.GetAll()
                    .Count(p => p.IsActive && p.Source == "SUBSCRIPTION_BOOST" && p.StartAt <= now && (!p.EndAt.HasValue || p.EndAt.Value >= now))
            };
        }

        public ServiceResult<int> RequestUpgradeSubscription(int companyId, int planId, string proofImageUrl, string transactionCode)
        {
            var comp = _unitOfWork.Companies.GetById(companyId);
            if (comp == null || comp.IsDeleted || comp.Status != "APPROVED")
                return ServiceResult<int>.Fail("Doanh nghiệp phải được duyệt (APPROVED) mới có thể đăng ký gói dịch vụ.");

            var plan = _unitOfWork.SubscriptionPlans.GetById(planId);
            if (plan == null || !plan.IsActive)
                return ServiceResult<int>.Fail("Gói dịch vụ không tồn tại hoặc đã ngừng cung cấp.");

            var txn = new SubscriptionTransaction
            {
                CompanyId = companyId,
                PlanId = planId,
                Amount = plan.PriceMonthly,
                PaymentMethod = "BANK_TRANSFER",
                TransactionCode = string.IsNullOrWhiteSpace(transactionCode)
                    ? $"SUB-{companyId}-{DateTime.Now:yyyyMMddHHmm}"
                    : transactionCode.Trim(),
                Status = "PENDING",
                ProofImageUrl = proofImageUrl,
                CreatedAt = DateTime.Now
            };
            _unitOfWork.SubscriptionTransactions.Add(txn);
            _unitOfWork.Complete();

            return ServiceResult<int>.Ok(txn.Id, $"Đã gửi yêu cầu đăng ký gói '{plan.Name}'. Admin sẽ kiểm tra và kích hoạt trong ít phút.");
        }

        public ServiceResult<bool> ApproveTransaction(int transactionId, int adminUserId, string note = null)
        {
            var txn = _unitOfWork.SubscriptionTransactions.GetById(transactionId);
            if (txn == null) return ServiceResult<bool>.Fail("Không tìm thấy giao dịch.");
            if (txn.Status != "PENDING") return ServiceResult<bool>.Fail("Giao dịch này đã được xử lý trước đó.");

            var plan = _unitOfWork.SubscriptionPlans.GetById(txn.PlanId);
            if (plan == null) return ServiceResult<bool>.Fail("Gói dịch vụ không tồn tại.");

            var subResult = ActivateSubscriptionInternal(txn.CompanyId, plan, adminUserId, null, null, note ?? $"Duyệt giao dịch #{txn.Id}");
            txn.Status = "PAID";
            txn.PaidAt = DateTime.Now;
            txn.SubscriptionId = subResult.Id;
            _unitOfWork.SubscriptionTransactions.Update(txn);
            _unitOfWork.Complete();

            return ServiceResult<bool>.Ok(true, $"Đã duyệt giao dịch #{txn.Id} và kích hoạt gói '{plan.Name}'.");
        }

        public ServiceResult<bool> RejectTransaction(int transactionId, int adminUserId, string note = null)
        {
            var txn = _unitOfWork.SubscriptionTransactions.GetById(transactionId);
            if (txn == null) return ServiceResult<bool>.Fail("Không tìm thấy giao dịch.");
            if (txn.Status != "PENDING") return ServiceResult<bool>.Fail("Chỉ có thể từ chối giao dịch đang chờ duyệt.");

            txn.Status = "FAILED";
            _unitOfWork.SubscriptionTransactions.Update(txn);
            _unitOfWork.Complete();
            return ServiceResult<bool>.Ok(true, $"Đã từ chối giao dịch #{txn.Id}.");
        }

        public ServiceResult<bool> GrantSubscriptionToCompany(int companyId, int planId, int adminUserId, int? customDays = null, int? bonusBoosts = null, string note = null)
        {
            var comp = _unitOfWork.Companies.GetById(companyId);
            if (comp == null || comp.IsDeleted)
                return ServiceResult<bool>.Fail("Doanh nghiệp không tồn tại.");

            var plan = _unitOfWork.SubscriptionPlans.GetById(planId);
            if (plan == null)
                return ServiceResult<bool>.Fail("Gói dịch vụ không tồn tại.");

            var sub = ActivateSubscriptionInternal(companyId, plan, adminUserId, customDays, bonusBoosts, note ?? "Admin cấp gói");

            var txn = new SubscriptionTransaction
            {
                CompanyId = companyId,
                PlanId = planId,
                SubscriptionId = sub.Id,
                Amount = 0,
                PaymentMethod = "ADMIN_GRANT",
                TransactionCode = $"ADM-{companyId}-{DateTime.Now:yyyyMMddHHmm}",
                Status = "PAID",
                CreatedAt = DateTime.Now,
                PaidAt = DateTime.Now
            };
            _unitOfWork.SubscriptionTransactions.Add(txn);
            _unitOfWork.Complete();

            return ServiceResult<bool>.Ok(true, $"Đã cấp gói '{plan.Name}' cho {comp.CompanyName} (hết hạn {sub.EndDate:dd/MM/yyyy}, {sub.RemainingBoosts} lượt Đẩy Top).");
        }

        public ServiceResult<bool> CancelCompanySubscription(int subscriptionId, int adminUserId)
        {
            var sub = _unitOfWork.CompanySubscriptions.GetById(subscriptionId);
            if (sub == null) return ServiceResult<bool>.Fail("Không tìm thấy gói đăng ký.");

            sub.Status = "CANCELLED";
            _unitOfWork.CompanySubscriptions.Update(sub);

            // Gỡ quyền lợi Section của gói nếu là SUBSCRIPTION_PERK
            var perkPlacements = _unitOfWork.CompanyPlacements.GetAll()
                .Where(p => p.CompanyId == sub.CompanyId && p.Source == "SUBSCRIPTION_PERK" && p.IsActive)
                .ToList();
            foreach (var p in perkPlacements)
            {
                p.IsActive = false;
                _unitOfWork.CompanyPlacements.Update(p);
            }

            _unitOfWork.Complete();
            return ServiceResult<bool>.Ok(true, "Đã hủy gói Subscription của doanh nghiệp.");
        }

        public ServiceResult<DateTime> BoostJob(int companyId, int jobId, int userId)
        {
            lock (_boostLock)
            {
                var job = _unitOfWork.Jobs.GetById(jobId);
                if (job == null || job.IsDeleted || job.CompanyId != companyId)
                    return ServiceResult<DateTime>.Fail("Tin tuyển dụng không thuộc doanh nghiệp của bạn.");
                if (job.Status != "PUBLISHED" || job.Deadline < DateTime.Today)
                    return ServiceResult<DateTime>.Fail("Chỉ có thể đẩy Top cho tin đang mở tuyển (PUBLISHED) và còn hạn.");

                var now = DateTime.Now;
                var sub = _unitOfWork.CompanySubscriptions.GetAll()
                    .Where(s => s.CompanyId == companyId && s.Status == "ACTIVE" && s.EndDate >= now)
                    .OrderByDescending(s => s.EndDate)
                    .FirstOrDefault();

                if (sub == null || sub.RemainingBoosts <= 0)
                    return ServiceResult<DateTime>.Fail("Bạn đã hết lượt Đẩy Top hoặc đang dùng gói Cơ bản. Vui lòng nâng cấp gói dịch vụ.");

                var plan = _unitOfWork.SubscriptionPlans.GetById(sub.PlanId);
                int boostDays = plan?.BoostDurationDays ?? 7;
                var expiresAt = now.AddDays(boostDays);

                var topSection = _unitOfWork.PlacementSections.GetAll()
                    .FirstOrDefault(s => s.Code == "SEARCH_JOB_TOP")
                    ?? _unitOfWork.PlacementSections.GetAll().FirstOrDefault(s => s.TargetType == "JOB");

                if (topSection == null)
                    return ServiceResult<DateTime>.Fail("Chưa cấu hình Section Đẩy Top trên hệ thống.");

                // Kiểm tra tin này có đang được boost active trong SEARCH_JOB_TOP chưa
                var activeExisting = _unitOfWork.JobPlacements.GetAll().FirstOrDefault(p =>
                    p.JobId == jobId && p.SectionId == topSection.Id && p.IsActive && (!p.EndAt.HasValue || p.EndAt.Value >= now));

                if (activeExisting != null && activeExisting.Source == "SUBSCRIPTION_BOOST")
                    return ServiceResult<DateTime>.Fail($"Tin này đang được Đẩy Top đến {activeExisting.EndAt:dd/MM/yyyy HH:mm}.");

                // Trừ 1 lượt Boost
                sub.RemainingBoosts -= 1;
                _unitOfWork.CompanySubscriptions.Update(sub);

                // Tạo hoặc gia hạn JobPlacement
                var placementRes = _curationService.AddOrUpdateJobPlacement(new CreateJobPlacementDto
                {
                    JobId = jobId,
                    SectionId = topSection.Id,
                    Priority = 70,
                    BadgeText = "TOP",
                    BadgeColor = "amber",
                    StartAt = now,
                    EndAt = expiresAt
                }, userId, "SUBSCRIPTION_BOOST");

                // Nếu gói có FeaturedCompanySlot, đẩy thêm vào HOME_BEST_JOBS với độ ưu tiên 60
                if (plan != null && plan.FeaturedCompanySlot)
                {
                    var homeBest = _unitOfWork.PlacementSections.GetAll().FirstOrDefault(s => s.Code == "HOME_BEST_JOBS");
                    if (homeBest != null)
                    {
                        _curationService.AddOrUpdateJobPlacement(new CreateJobPlacementDto
                        {
                            JobId = jobId,
                            SectionId = homeBest.Id,
                            Priority = 60,
                            BadgeText = "HOT",
                            BadgeColor = "rose",
                            StartAt = now,
                            EndAt = expiresAt
                        }, userId, "SUBSCRIPTION_BOOST");
                    }
                }

                _unitOfWork.JobBoostLogs.Add(new JobBoostLog
                {
                    CompanyId = companyId,
                    JobId = jobId,
                    SubscriptionId = sub.Id,
                    PlacementId = placementRes.Data,
                    UsedByUserId = userId,
                    CreatedAt = now,
                    ExpiresAt = expiresAt
                });
                _unitOfWork.Complete();

                return ServiceResult<DateTime>.Ok(expiresAt, $"Đẩy Top thành công! Tin \"{job.Title}\" được ưu tiên đến {expiresAt:dd/MM/yyyy HH:mm}.");
            }
        }

        public int ExpireOutdatedSubscriptions()
        {
            var now = DateTime.Now;
            var expired = _unitOfWork.CompanySubscriptions.GetAll()
                .Where(s => s.Status == "ACTIVE" && s.EndDate < now)
                .ToList();

            foreach (var sub in expired)
            {
                sub.Status = "EXPIRED";
                _unitOfWork.CompanySubscriptions.Update(sub);

                var perks = _unitOfWork.CompanyPlacements.GetAll()
                    .Where(p => p.CompanyId == sub.CompanyId && p.Source == "SUBSCRIPTION_PERK" && p.IsActive)
                    .ToList();
                foreach (var p in perks)
                {
                    p.IsActive = false;
                    _unitOfWork.CompanyPlacements.Update(p);
                }
            }

            if (expired.Any()) _unitOfWork.Complete();
            return expired.Count;
        }

        private CompanySubscription ActivateSubscriptionInternal(int companyId, SubscriptionPlan plan, int adminUserId, int? customDays, int? bonusBoosts, string note)
        {
            var now = DateTime.Now;
            // Đánh dấu các subscription ACTIVE cũ là EXPIRED
            var oldActives = _unitOfWork.CompanySubscriptions.GetAll()
                .Where(s => s.CompanyId == companyId && s.Status == "ACTIVE")
                .ToList();
            int carryOverBoosts = oldActives.Sum(s => Math.Max(0, s.RemainingBoosts));
            foreach (var old in oldActives)
            {
                old.Status = "EXPIRED";
                _unitOfWork.CompanySubscriptions.Update(old);
            }

            int days = customDays ?? plan.DurationDays;
            int boosts = plan.BoostCreditsPerCycle + (bonusBoosts ?? 0) + carryOverBoosts;
            var endDate = now.AddDays(days);

            var sub = new CompanySubscription
            {
                CompanyId = companyId,
                PlanId = plan.Id,
                Status = "ACTIVE",
                StartDate = now,
                EndDate = endDate,
                RemainingBoosts = boosts,
                ApprovedByAdminId = adminUserId,
                Note = note,
                CreatedAt = now
            };
            _unitOfWork.CompanySubscriptions.Add(sub);
            _unitOfWork.Complete();

            // Nếu gói có quyền FeaturedCompanySlot -> tự động đưa công ty vào HOME_TOP_BRANDS & COMPANY_FEATURED
            if (plan.FeaturedCompanySlot)
            {
                var compSections = _unitOfWork.PlacementSections.GetAll()
                    .Where(s => s.TargetType == "COMPANY" && s.IsActive)
                    .ToList();
                foreach (var sec in compSections)
                {
                    _curationService.AddOrUpdateCompanyPlacement(new CreateCompanyPlacementDto
                    {
                        CompanyId = companyId,
                        SectionId = sec.Id,
                        Priority = 60,
                        BadgeText = plan.BadgeLabel ?? "PRO",
                        StartAt = now,
                        EndAt = endDate
                    }, adminUserId, "SUBSCRIPTION_PERK");
                }
            }

            return sub;
        }

        private static CompanySubscriptionDto MapSubscription(CompanySubscription s, Company c, SubscriptionPlan p)
        {
            return new CompanySubscriptionDto
            {
                Id = s.Id,
                CompanyId = s.CompanyId,
                CompanyName = c?.CompanyName ?? $"Company #{s.CompanyId}",
                TaxCode = c?.TaxCode ?? "",
                PlanId = s.PlanId,
                PlanCode = p?.Code ?? "",
                PlanName = p?.Name ?? "N/A",
                PriceMonthly = p?.PriceMonthly ?? 0,
                MaxActiveJobs = p?.MaxActiveJobs ?? 5,
                BoostDurationDays = p?.BoostDurationDays ?? 7,
                FeaturedCompanySlot = p?.FeaturedCompanySlot ?? false,
                BadgeLabel = p?.BadgeLabel,
                Status = s.Status,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                RemainingBoosts = s.RemainingBoosts,
                Note = s.Note,
                CreatedAt = s.CreatedAt
            };
        }
    }
}
