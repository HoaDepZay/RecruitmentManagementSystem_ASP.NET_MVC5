using System;
using System.Web.Mvc;
using RMS.BLL.Services;
using RMS.Core.Interfaces;
using RMS.DAL;
using RMS.DAL.UnitOfWork;
using Unity;
using Unity.Injection;
using Unity.Lifetime;
using Unity.Mvc5;

namespace RMS.Web
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();

            container.RegisterFactory<AppDbContext>(
                c =>
                {
                    var connStr = AppConfigHelper.Get("ConnectionStrings:DefaultConnection")
                        ?? System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
                        ?? "";
                    return new AppDbContext(connStr);
                },
                new HierarchicalLifetimeManager());

            container.RegisterType<IUnitOfWork, UnitOfWork>(new HierarchicalLifetimeManager());

            container.RegisterType<IEmailService, EmailService>(new HierarchicalLifetimeManager());
            container.RegisterType<IAuthService, AuthService>(new HierarchicalLifetimeManager());
            container.RegisterType<IApplicationService, ApplicationService>(new HierarchicalLifetimeManager());
            container.RegisterType<IJobService, JobService>(new HierarchicalLifetimeManager());
            container.RegisterType<ICompanyService, CompanyService>(new HierarchicalLifetimeManager());
            container.RegisterType<ICompanyMemberService, CompanyMemberService>(new HierarchicalLifetimeManager());
            container.RegisterType<ICandidateService, CandidateService>(new HierarchicalLifetimeManager());
            container.RegisterType<IJobAlertService, JobAlertService>(new HierarchicalLifetimeManager());
            container.RegisterType<IAdminAnalyticsService, AdminAnalyticsService>(new HierarchicalLifetimeManager());
            container.RegisterType<ICurationService, CurationService>(new HierarchicalLifetimeManager());
            container.RegisterType<ISubscriptionService, SubscriptionService>(new HierarchicalLifetimeManager());
            container.RegisterType<ICategoryService, CategoryService>(new HierarchicalLifetimeManager());
            container.RegisterType<IPermissionService, PermissionService>(new HierarchicalLifetimeManager());
            container.RegisterType<IStaffService, StaffService>(new HierarchicalLifetimeManager());
            container.RegisterType<IAiProviderService, GeminiAiProvider>(new InjectionConstructor());
            container.RegisterType<IAiToolExecutor, AiToolExecutor>(new HierarchicalLifetimeManager());
            container.RegisterType<IAiAssistantService, AiAssistantService>(new HierarchicalLifetimeManager());
            container.RegisterType<ITaxCodeLookupService, VietQrTaxCodeService>(new InjectionConstructor());
            container.RegisterType<ICompanyReviewService, CompanyReviewService>(new HierarchicalLifetimeManager());
            container.RegisterType<IFollowCompanyService, FollowCompanyService>(new HierarchicalLifetimeManager());
            container.RegisterType<ICareerExpectationService, CareerExpectationService>(new HierarchicalLifetimeManager());
            container.RegisterType<ITrustSafetyService, TrustSafetyService>(new HierarchicalLifetimeManager());
            container.RegisterType<MinioStorageService>(new InjectionConstructor());
            container.RegisterType<EvidenceMinioStorageService>(new InjectionConstructor());
            container.RegisterType<IStorageService, MinioStorageService>(new InjectionConstructor());
            container.RegisterType<IEvidenceStorageService, EvidenceMinioStorageService>(new InjectionConstructor());
            container.RegisterType<IRealtimeNotifier, RMS.Web.Hubs.SignalRRealtimeNotifier>(new ContainerControlledLifetimeManager());
            container.RegisterType<RMS.Web.Helpers.IMemoryCache, RMS.Web.Helpers.AppMemoryCache>(new ContainerControlledLifetimeManager());
            container.RegisterType<INotificationService, NotificationService>(new HierarchicalLifetimeManager());
            container.RegisterType<JobExpireScheduler>(new HierarchicalLifetimeManager());

            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}
