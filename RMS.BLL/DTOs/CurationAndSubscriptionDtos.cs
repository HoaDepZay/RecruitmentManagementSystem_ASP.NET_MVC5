using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RMS.BLL.DTOs
{
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public static ServiceResult<T> Ok(T data, string message = null)
            => new ServiceResult<T> { Success = true, Data = data, Message = message };

        public static ServiceResult<T> Fail(string message)
            => new ServiceResult<T> { Success = false, Message = message };
    }

    public class PlacementSectionDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string TargetType { get; set; }
        public int MaxSlots { get; set; }
        public bool IsActive { get; set; }
        public int ActiveCount { get; set; }
    }

    public class JobPlacementItemDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string JobStatus { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int SectionId { get; set; }
        public string SectionCode { get; set; }
        public string SectionName { get; set; }
        public int Priority { get; set; }
        public string BadgeText { get; set; }
        public string BadgeColor { get; set; }
        public string Source { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime? EndAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsCurrentlyEffective { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CompanyPlacementItemDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyStatus { get; set; }
        public string LogoUrl { get; set; }
        public int SectionId { get; set; }
        public string SectionCode { get; set; }
        public string SectionName { get; set; }
        public int Priority { get; set; }
        public string BadgeText { get; set; }
        public string Source { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime? EndAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsCurrentlyEffective { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateJobPlacementDto
    {
        [Required(ErrorMessage = "Vui lòng chọn tin tuyển dụng.")]
        public int JobId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Section hiển thị.")]
        public int SectionId { get; set; }

        [Range(1, 9999)]
        public int Priority { get; set; } = 100;

        [MaxLength(30)]
        public string BadgeText { get; set; }

        [MaxLength(20)]
        public string BadgeColor { get; set; } = "emerald";

        public DateTime StartAt { get; set; } = DateTime.Now;
        public DateTime? EndAt { get; set; }
    }

    public class CreateCompanyPlacementDto
    {
        [Required(ErrorMessage = "Vui lòng chọn doanh nghiệp.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Section hiển thị.")]
        public int SectionId { get; set; }

        [Range(1, 9999)]
        public int Priority { get; set; } = 100;

        [MaxLength(30)]
        public string BadgeText { get; set; }

        public DateTime StartAt { get; set; } = DateTime.Now;
        public DateTime? EndAt { get; set; }
    }

    public class SubscriptionPlanDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal PriceMonthly { get; set; }
        public int DurationDays { get; set; }
        public int MaxActiveJobs { get; set; }
        public int BoostCreditsPerCycle { get; set; }
        public int BoostDurationDays { get; set; }
        public bool FeaturedCompanySlot { get; set; }
        public string BadgeLabel { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int ActiveSubscribersCount { get; set; }
    }

    public class SaveSubscriptionPlanDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Mã gói không được để trống.")]
        [MaxLength(30)]
        public string Code { get; set; }

        [Required(ErrorMessage = "Tên gói không được để trống.")]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Range(0, 1000000000)]
        public decimal PriceMonthly { get; set; }

        [Range(1, 3650)]
        public int DurationDays { get; set; } = 30;

        [Range(1, 10000)]
        public int MaxActiveJobs { get; set; } = 5;

        [Range(0, 1000)]
        public int BoostCreditsPerCycle { get; set; } = 0;

        [Range(1, 365)]
        public int BoostDurationDays { get; set; } = 7;

        public bool FeaturedCompanySlot { get; set; }

        [MaxLength(30)]
        public string BadgeLabel { get; set; }

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; } = 1;
    }

    public class CompanySubscriptionDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string TaxCode { get; set; }
        public int PlanId { get; set; }
        public string PlanCode { get; set; }
        public string PlanName { get; set; }
        public decimal PriceMonthly { get; set; }
        public int MaxActiveJobs { get; set; }
        public int BoostDurationDays { get; set; }
        public bool FeaturedCompanySlot { get; set; }
        public string BadgeLabel { get; set; }
        public string Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int RemainingBoosts { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SubscriptionTransactionDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public string PlanCode { get; set; }
        public int? SubscriptionId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string TransactionCode { get; set; }
        public string Status { get; set; }
        public string ProofImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
    }

    public class JobBoostLogDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsActiveNow => ExpiresAt >= DateTime.Now;
    }

    public class SubscriptionRevenueSummaryDto
    {
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int ActivePaidSubscriptions { get; set; }
        public int PendingTransactionsCount { get; set; }
        public int ActiveBoostedJobsCount { get; set; }
    }
}
