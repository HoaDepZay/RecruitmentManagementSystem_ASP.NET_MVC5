using System.Data.Entity;
using RMS.Core.Entities;

namespace RMS.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(string connectionString) : base(connectionString)
        {
            Database.SetInitializer<AppDbContext>(null);
        }

        // Bảng hiện có
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<JobSubCategory> JobSubCategories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Level> Levels { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserOtp> UserOtps { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyMember> CompanyMembers { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<CandidateCv> CandidateCvs { get; set; }
        public DbSet<CandidateSkill> CandidateSkills { get; set; }
        public DbSet<CandidateExperience> CandidateExperiences { get; set; }
        public DbSet<CandidateEducation> CandidateEducations { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobCategory> JobCategories { get; set; }
        public DbSet<JobLocation> JobLocations { get; set; }
        public DbSet<SavedJob> SavedJobs { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<ApplicationHistory> ApplicationHistories { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<JobReport> JobReports { get; set; }

        // Bảng Candidate-Centric mới
        public DbSet<CandidateJobAlert> CandidateJobAlerts { get; set; }
        public DbSet<CompanyReview> CompanyReviews { get; set; }
        public DbSet<CandidateFollowedCompany> CandidateFollowedCompanies { get; set; }
        public DbSet<CandidateCareerExpectation> CandidateCareerExpectations { get; set; }

        // Curation & Subscription
        public DbSet<PlacementSection> PlacementSections { get; set; }
        public DbSet<JobPlacement> JobPlacements { get; set; }
        public DbSet<CompanyPlacement> CompanyPlacements { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<CompanySubscription> CompanySubscriptions { get; set; }
        public DbSet<SubscriptionTransaction> SubscriptionTransactions { get; set; }
        public DbSet<JobBoostLog> JobBoostLogs { get; set; }

        // Internal Staff RBAC & Delegation
        public DbSet<InternalStaffProfile> InternalStaffProfiles { get; set; }
        public DbSet<InternalStaffInvitation> InternalStaffInvitations { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<PermissionGroup> PermissionGroups { get; set; }
        public DbSet<PermissionGroupItem> PermissionGroupItems { get; set; }
        public DbSet<StaffPermissionGroup> StaffPermissionGroups { get; set; }
        public DbSet<StaffDirectPermission> StaffDirectPermissions { get; set; }
        public DbSet<PermissionRequest> PermissionRequests { get; set; }
        public DbSet<StaffAuditLog> StaffAuditLogs { get; set; }

        // Trust & Safety / Anti-Scam Reporting
        public DbSet<ReportEvidence> ReportEvidences { get; set; }
        public DbSet<EntityBlacklist> EntityBlacklists { get; set; }
        public DbSet<TrustSafetySetting> TrustSafetySettings { get; set; }
        public DbSet<PenaltyAppeal> PenaltyAppeals { get; set; }
        public DbSet<JobOffer> JobOffers { get; set; }

        // AI Assistant
        public DbSet<AiConversation> AiConversations { get; set; }
        public DbSet<AiMessage> AiMessages { get; set; }
        public DbSet<AiUsageLog> AiUsageLogs { get; set; }
        public DbSet<AiSetting> AiSettings { get; set; }
        public DbSet<AiUserQuota> AiUserQuotas { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite Keys
            modelBuilder.Entity<CompanyMember>()
                .HasKey(cm => new { cm.CompanyId, cm.UserId });

            modelBuilder.Entity<JobCategory>()
                .HasKey(jc => new { jc.JobId, jc.CategoryId });

            modelBuilder.Entity<JobSubCategory>()
                .HasKey(jsc => new { jsc.JobId, jsc.SubCategoryId });

            modelBuilder.Entity<JobLocation>()
                .HasKey(jl => new { jl.JobId, jl.LocationId });

            modelBuilder.Entity<SavedJob>()
                .HasKey(sj => new { sj.CandidateId, sj.JobId });

            // Composite PK cho CandidateFollowedCompany
            modelBuilder.Entity<CandidateFollowedCompany>()
                .HasKey(fc => new { fc.CandidateId, fc.CompanyId });

            // Relationships to prevent circular cascade delete
            modelBuilder.Entity<CompanyMember>()
                .HasRequired(cm => cm.Company)
                .WithMany(c => c.CompanyMembers)
                .HasForeignKey(cm => cm.CompanyId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CompanyMember>()
                .HasRequired(cm => cm.User)
                .WithMany(u => u.CompanyMembers)
                .HasForeignKey(cm => cm.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Candidate>()
                .HasRequired(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<JobCategory>()
                .HasRequired(jc => jc.Job)
                .WithMany(j => j.JobCategories)
                .HasForeignKey(jc => jc.JobId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<JobCategory>()
                .HasRequired(jc => jc.Category)
                .WithMany(c => c.JobCategories)
                .HasForeignKey(jc => jc.CategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<JobLocation>()
                .HasRequired(jl => jl.Job)
                .WithMany(j => j.JobLocations)
                .HasForeignKey(jl => jl.JobId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<JobLocation>()
                .HasRequired(jl => jl.Location)
                .WithMany(l => l.JobLocations)
                .HasForeignKey(jl => jl.LocationId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SavedJob>()
                .HasRequired(sj => sj.Candidate)
                .WithMany(c => c.SavedJobs)
                .HasForeignKey(sj => sj.CandidateId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SavedJob>()
                .HasRequired(sj => sj.Job)
                .WithMany(j => j.SavedJobs)
                .HasForeignKey(sj => sj.JobId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Application>()
                .HasRequired(a => a.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Application>()
                .HasRequired(a => a.Candidate)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.CandidateId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Application>()
                .HasRequired(a => a.CandidateCv)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.CvId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ApplicationHistory>()
                .HasRequired(ah => ah.Application)
                .WithMany(a => a.ApplicationHistories)
                .HasForeignKey(ah => ah.ApplicationId)
                .WillCascadeOnDelete(false);

            // ---- Candidate-Centric relationships ----

            // CandidateJobAlert → Candidate (no cascade)
            modelBuilder.Entity<CandidateJobAlert>()
                .HasRequired(ja => ja.Candidate)
                .WithMany(c => c.CandidateJobAlerts)
                .HasForeignKey(ja => ja.CandidateId)
                .WillCascadeOnDelete(false);

            // CandidateJobAlert → Category (optional)
            modelBuilder.Entity<CandidateJobAlert>()
                .HasOptional(ja => ja.Category)
                .WithMany()
                .HasForeignKey(ja => ja.CategoryId)
                .WillCascadeOnDelete(false);

            // CandidateJobAlert → Location (optional)
            modelBuilder.Entity<CandidateJobAlert>()
                .HasOptional(ja => ja.Location)
                .WithMany()
                .HasForeignKey(ja => ja.LocationId)
                .WillCascadeOnDelete(false);

            // CompanyReview → Candidate (no cascade)
            modelBuilder.Entity<CompanyReview>()
                .HasRequired(r => r.Candidate)
                .WithMany(c => c.CompanyReviews)
                .HasForeignKey(r => r.CandidateId)
                .WillCascadeOnDelete(false);

            // CompanyReview → Company (no cascade)
            modelBuilder.Entity<CompanyReview>()
                .HasRequired(r => r.Company)
                .WithMany(c => c.CompanyReviews)
                .HasForeignKey(r => r.CompanyId)
                .WillCascadeOnDelete(false);

            // CandidateFollowedCompany → Candidate (no cascade)
            modelBuilder.Entity<CandidateFollowedCompany>()
                .HasRequired(fc => fc.Candidate)
                .WithMany(c => c.FollowedCompanies)
                .HasForeignKey(fc => fc.CandidateId)
                .WillCascadeOnDelete(false);

            // CandidateFollowedCompany → Company (no cascade)
            modelBuilder.Entity<CandidateFollowedCompany>()
                .HasRequired(fc => fc.Company)
                .WithMany(c => c.FollowedByUsers)
                .HasForeignKey(fc => fc.CompanyId)
                .WillCascadeOnDelete(false);

            // CandidateCareerExpectation → Candidate (no cascade)
            modelBuilder.Entity<CandidateCareerExpectation>()
                .HasRequired(ce => ce.Candidate)
                .WithMany()
                .HasForeignKey(ce => ce.CandidateId)
                .WillCascadeOnDelete(false);

            // CandidateCareerExpectation → Location (optional)
            modelBuilder.Entity<CandidateCareerExpectation>()
                .HasOptional(ce => ce.DesiredLocation)
                .WithMany()
                .HasForeignKey(ce => ce.DesiredLocationId)
                .WillCascadeOnDelete(false);

            // CandidateCareerExpectation → Category (optional)
            modelBuilder.Entity<CandidateCareerExpectation>()
                .HasOptional(ce => ce.DesiredCategory)
                .WithMany()
                .HasForeignKey(ce => ce.DesiredCategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CandidateCareerExpectation>()
                .HasOptional(ce => ce.DesiredSubCategory)
                .WithMany()
                .HasForeignKey(ce => ce.DesiredSubCategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CandidateJobAlert>()
                .HasOptional(ja => ja.SubCategory)
                .WithMany()
                .HasForeignKey(ja => ja.SubCategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SubCategory>()
                .HasRequired(sc => sc.Category)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(sc => sc.CategoryId)
                .WillCascadeOnDelete(false);

            // Curation & Subscription relationships (no cascade)
            modelBuilder.Entity<JobPlacement>()
                .HasRequired(jp => jp.Job)
                .WithMany()
                .HasForeignKey(jp => jp.JobId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<JobPlacement>()
                .HasRequired(jp => jp.Section)
                .WithMany(s => s.JobPlacements)
                .HasForeignKey(jp => jp.SectionId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CompanyPlacement>()
                .HasRequired(cp => cp.Company)
                .WithMany()
                .HasForeignKey(cp => cp.CompanyId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CompanyPlacement>()
                .HasRequired(cp => cp.Section)
                .WithMany(s => s.CompanyPlacements)
                .HasForeignKey(cp => cp.SectionId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CompanySubscription>()
                .HasRequired(cs => cs.Company)
                .WithMany()
                .HasForeignKey(cs => cs.CompanyId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CompanySubscription>()
                .HasRequired(cs => cs.Plan)
                .WithMany(p => p.CompanySubscriptions)
                .HasForeignKey(cs => cs.PlanId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SubscriptionTransaction>()
                .HasRequired(st => st.Company)
                .WithMany()
                .HasForeignKey(st => st.CompanyId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SubscriptionTransaction>()
                .HasRequired(st => st.Plan)
                .WithMany()
                .HasForeignKey(st => st.PlanId)
                .WillCascadeOnDelete(false);

            // Staff RBAC & Delegation
            modelBuilder.Entity<PermissionGroupItem>()
                .HasKey(pgi => new { pgi.GroupId, pgi.PermissionId });

            modelBuilder.Entity<PermissionGroupItem>()
                .HasRequired(pgi => pgi.PermissionGroup)
                .WithMany(pg => pg.Items)
                .HasForeignKey(pgi => pgi.GroupId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PermissionGroupItem>()
                .HasRequired(pgi => pgi.Permission)
                .WithMany()
                .HasForeignKey(pgi => pgi.PermissionId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<StaffPermissionGroup>()
                .HasRequired(spg => spg.StaffUser)
                .WithMany()
                .HasForeignKey(spg => spg.StaffUserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<StaffPermissionGroup>()
                .HasRequired(spg => spg.PermissionGroup)
                .WithMany()
                .HasForeignKey(spg => spg.GroupId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<StaffDirectPermission>()
                .HasRequired(sdp => sdp.StaffUser)
                .WithMany()
                .HasForeignKey(sdp => sdp.StaffUserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<StaffDirectPermission>()
                .HasRequired(sdp => sdp.Permission)
                .WithMany()
                .HasForeignKey(sdp => sdp.PermissionId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PermissionRequest>()
                .HasRequired(pr => pr.RequesterUser)
                .WithMany()
                .HasForeignKey(pr => pr.RequesterUserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PermissionRequest>()
                .HasRequired(pr => pr.Permission)
                .WithMany()
                .HasForeignKey(pr => pr.PermissionId)
                .WillCascadeOnDelete(false);
        }
    }
}
