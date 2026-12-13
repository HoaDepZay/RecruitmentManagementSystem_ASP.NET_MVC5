using System;
using RMS.Core.Entities;

namespace RMS.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Repositories hiện có
        IGenericRepository<User> Users { get; }
        IGenericRepository<UserOtp> UserOtps { get; }
        IGenericRepository<UserRefreshToken> UserRefreshTokens { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<SubCategory> SubCategories { get; }
        IGenericRepository<JobSubCategory> JobSubCategories { get; }
        IGenericRepository<Location> Locations { get; }
        IGenericRepository<Level> Levels { get; }
        IGenericRepository<Company> Companies { get; }
        IGenericRepository<CompanyMember> CompanyMembers { get; }
        IGenericRepository<Candidate> Candidates { get; }
        IGenericRepository<CandidateCv> CandidateCvs { get; }
        IGenericRepository<CandidateSkill> CandidateSkills { get; }
        IGenericRepository<CandidateExperience> CandidateExperiences { get; }
        IGenericRepository<CandidateEducation> CandidateEducations { get; }
        IGenericRepository<Job> Jobs { get; }
        IGenericRepository<JobCategory> JobCategories { get; }
        IGenericRepository<JobLocation> JobLocations { get; }
        IGenericRepository<SavedJob> SavedJobs { get; }
        IGenericRepository<Application> Applications { get; }
        IGenericRepository<ApplicationHistory> ApplicationHistories { get; }
        IGenericRepository<JobOffer> JobOffers { get; }
        IGenericRepository<Notification> Notifications { get; }
        IGenericRepository<JobReport> JobReports { get; }
        // Trust & Safety
        IGenericRepository<ReportEvidence> ReportEvidences { get; }
        IGenericRepository<EntityBlacklist> EntityBlacklists { get; }
        IGenericRepository<TrustSafetySetting> TrustSafetySettings { get; }
        IGenericRepository<PenaltyAppeal> PenaltyAppeals { get; }

        // AI Assistant
        IGenericRepository<AiConversation> AiConversations { get; }
        IGenericRepository<AiMessage> AiMessages { get; }
        IGenericRepository<AiUsageLog> AiUsageLogs { get; }
        IGenericRepository<AiSetting> AiSettings { get; }
        IGenericRepository<AiUserQuota> AiUserQuotas { get; }

        // Repositories Candidate-Centric mới
        IGenericRepository<CandidateJobAlert> CandidateJobAlerts { get; }
        IGenericRepository<CompanyReview> CompanyReviews { get; }
        IGenericRepository<CandidateFollowedCompany> CandidateFollowedCompanies { get; }
        IGenericRepository<CandidateCareerExpectation> CandidateCareerExpectations { get; }

        // Curation & Subscription
        IGenericRepository<PlacementSection> PlacementSections { get; }
        IGenericRepository<JobPlacement> JobPlacements { get; }
        IGenericRepository<CompanyPlacement> CompanyPlacements { get; }
        IGenericRepository<SubscriptionPlan> SubscriptionPlans { get; }
        IGenericRepository<CompanySubscription> CompanySubscriptions { get; }
        IGenericRepository<SubscriptionTransaction> SubscriptionTransactions { get; }
        IGenericRepository<JobBoostLog> JobBoostLogs { get; }

        // Staff RBAC & Delegation
        IGenericRepository<InternalStaffProfile> InternalStaffProfiles { get; }
        IGenericRepository<InternalStaffInvitation> InternalStaffInvitations { get; }
        IGenericRepository<Permission> Permissions { get; }
        IGenericRepository<PermissionGroup> PermissionGroups { get; }
        IGenericRepository<PermissionGroupItem> PermissionGroupItems { get; }
        IGenericRepository<StaffPermissionGroup> StaffPermissionGroups { get; }
        IGenericRepository<StaffDirectPermission> StaffDirectPermissions { get; }
        IGenericRepository<PermissionRequest> PermissionRequests { get; }
        IGenericRepository<StaffAuditLog> StaffAuditLogs { get; }

        int Complete();
    }
}
