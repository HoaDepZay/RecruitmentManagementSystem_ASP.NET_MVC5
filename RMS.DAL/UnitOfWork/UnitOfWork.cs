using System;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.DAL.Repositories;

namespace RMS.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        // Repositories hiện có
        public IGenericRepository<User> Users { get; private set; }
        public IGenericRepository<UserOtp> UserOtps { get; private set; }
        public IGenericRepository<UserRefreshToken> UserRefreshTokens { get; private set; }
        public IGenericRepository<Category> Categories { get; private set; }
        public IGenericRepository<SubCategory> SubCategories { get; private set; }
        public IGenericRepository<JobSubCategory> JobSubCategories { get; private set; }
        public IGenericRepository<Location> Locations { get; private set; }
        public IGenericRepository<Level> Levels { get; private set; }
        public IGenericRepository<Company> Companies { get; private set; }
        public IGenericRepository<CompanyMember> CompanyMembers { get; private set; }
        public IGenericRepository<Candidate> Candidates { get; private set; }
        public IGenericRepository<CandidateCv> CandidateCvs { get; private set; }
        public IGenericRepository<CandidateSkill> CandidateSkills { get; private set; }
        public IGenericRepository<CandidateExperience> CandidateExperiences { get; private set; }
        public IGenericRepository<CandidateEducation> CandidateEducations { get; private set; }
        public IGenericRepository<Job> Jobs { get; private set; }
        public IGenericRepository<JobCategory> JobCategories { get; private set; }
        public IGenericRepository<JobLocation> JobLocations { get; private set; }
        public IGenericRepository<SavedJob> SavedJobs { get; private set; }
        public IGenericRepository<Application> Applications { get; private set; }
        public IGenericRepository<ApplicationHistory> ApplicationHistories { get; private set; }
        public IGenericRepository<Notification> Notifications { get; private set; }
        public IGenericRepository<JobReport> JobReports { get; private set; }

        // Repositories Candidate-Centric mới
        public IGenericRepository<CandidateJobAlert> CandidateJobAlerts { get; private set; }
        public IGenericRepository<CompanyReview> CompanyReviews { get; private set; }
        public IGenericRepository<CandidateFollowedCompany> CandidateFollowedCompanies { get; private set; }
        public IGenericRepository<CandidateCareerExpectation> CandidateCareerExpectations { get; private set; }

        // Curation & Subscription
        public IGenericRepository<PlacementSection> PlacementSections { get; private set; }
        public IGenericRepository<JobPlacement> JobPlacements { get; private set; }
        public IGenericRepository<CompanyPlacement> CompanyPlacements { get; private set; }
        public IGenericRepository<SubscriptionPlan> SubscriptionPlans { get; private set; }
        public IGenericRepository<CompanySubscription> CompanySubscriptions { get; private set; }
        public IGenericRepository<SubscriptionTransaction> SubscriptionTransactions { get; private set; }
        public IGenericRepository<JobBoostLog> JobBoostLogs { get; private set; }

        // Staff RBAC & Delegation
        public IGenericRepository<InternalStaffProfile> InternalStaffProfiles { get; private set; }
        public IGenericRepository<InternalStaffInvitation> InternalStaffInvitations { get; private set; }
        public IGenericRepository<Permission> Permissions { get; private set; }
        public IGenericRepository<PermissionGroup> PermissionGroups { get; private set; }
        public IGenericRepository<PermissionGroupItem> PermissionGroupItems { get; private set; }
        public IGenericRepository<StaffPermissionGroup> StaffPermissionGroups { get; private set; }
        public IGenericRepository<StaffDirectPermission> StaffDirectPermissions { get; private set; }
        public IGenericRepository<PermissionRequest> PermissionRequests { get; private set; }
        public IGenericRepository<StaffAuditLog> StaffAuditLogs { get; private set; }

        // Trust & Safety
        public IGenericRepository<ReportEvidence> ReportEvidences { get; private set; }
        public IGenericRepository<EntityBlacklist> EntityBlacklists { get; private set; }
        public IGenericRepository<TrustSafetySetting> TrustSafetySettings { get; private set; }
        public IGenericRepository<PenaltyAppeal> PenaltyAppeals { get; private set; }
        public IGenericRepository<JobOffer> JobOffers { get; private set; }

        // AI Assistant
        public IGenericRepository<AiConversation> AiConversations { get; private set; }
        public IGenericRepository<AiMessage> AiMessages { get; private set; }
        public IGenericRepository<AiUsageLog> AiUsageLogs { get; private set; }
        public IGenericRepository<AiSetting> AiSettings { get; private set; }
        public IGenericRepository<AiUserQuota> AiUserQuotas { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Users = new GenericRepository<User>(_context);
            UserOtps = new GenericRepository<UserOtp>(_context);
            UserRefreshTokens = new GenericRepository<UserRefreshToken>(_context);
            Categories = new GenericRepository<Category>(_context);
            SubCategories = new GenericRepository<SubCategory>(_context);
            JobSubCategories = new GenericRepository<JobSubCategory>(_context);
            Locations = new GenericRepository<Location>(_context);
            Levels = new GenericRepository<Level>(_context);
            Companies = new GenericRepository<Company>(_context);
            CompanyMembers = new GenericRepository<CompanyMember>(_context);
            Candidates = new GenericRepository<Candidate>(_context);
            CandidateCvs = new GenericRepository<CandidateCv>(_context);
            CandidateSkills = new GenericRepository<CandidateSkill>(_context);
            CandidateExperiences = new GenericRepository<CandidateExperience>(_context);
            CandidateEducations = new GenericRepository<CandidateEducation>(_context);
            Jobs = new GenericRepository<Job>(_context);
            JobCategories = new GenericRepository<JobCategory>(_context);
            JobLocations = new GenericRepository<JobLocation>(_context);
            SavedJobs = new GenericRepository<SavedJob>(_context);
            Applications = new GenericRepository<Application>(_context);
            ApplicationHistories = new GenericRepository<ApplicationHistory>(_context);
            Notifications = new GenericRepository<Notification>(_context);
            JobReports = new GenericRepository<JobReport>(_context);

            // Khởi tạo repositories Candidate-Centric mới
            CandidateJobAlerts = new GenericRepository<CandidateJobAlert>(_context);
            CompanyReviews = new GenericRepository<CompanyReview>(_context);
            CandidateFollowedCompanies = new GenericRepository<CandidateFollowedCompany>(_context);
            CandidateCareerExpectations = new GenericRepository<CandidateCareerExpectation>(_context);

            // Curation & Subscription
            PlacementSections = new GenericRepository<PlacementSection>(_context);
            JobPlacements = new GenericRepository<JobPlacement>(_context);
            CompanyPlacements = new GenericRepository<CompanyPlacement>(_context);
            SubscriptionPlans = new GenericRepository<SubscriptionPlan>(_context);
            CompanySubscriptions = new GenericRepository<CompanySubscription>(_context);
            SubscriptionTransactions = new GenericRepository<SubscriptionTransaction>(_context);
            JobBoostLogs = new GenericRepository<JobBoostLog>(_context);

            // Staff RBAC & Delegation
            InternalStaffProfiles = new GenericRepository<InternalStaffProfile>(_context);
            InternalStaffInvitations = new GenericRepository<InternalStaffInvitation>(_context);
            Permissions = new GenericRepository<Permission>(_context);
            PermissionGroups = new GenericRepository<PermissionGroup>(_context);
            PermissionGroupItems = new GenericRepository<PermissionGroupItem>(_context);
            StaffPermissionGroups = new GenericRepository<StaffPermissionGroup>(_context);
            StaffDirectPermissions = new GenericRepository<StaffDirectPermission>(_context);
            PermissionRequests = new GenericRepository<PermissionRequest>(_context);
            StaffAuditLogs = new GenericRepository<StaffAuditLog>(_context);

            // Trust & Safety
            ReportEvidences = new GenericRepository<ReportEvidence>(_context);
            EntityBlacklists = new GenericRepository<EntityBlacklist>(_context);
            TrustSafetySettings = new GenericRepository<TrustSafetySetting>(_context);
            PenaltyAppeals = new GenericRepository<PenaltyAppeal>(_context);
            JobOffers = new GenericRepository<JobOffer>(_context);

            // AI Assistant
            AiConversations = new GenericRepository<AiConversation>(_context);
            AiMessages = new GenericRepository<AiMessage>(_context);
            AiUsageLogs = new GenericRepository<AiUsageLog>(_context);
            AiSettings = new GenericRepository<AiSetting>(_context);
            AiUserQuotas = new GenericRepository<AiUserQuota>(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
