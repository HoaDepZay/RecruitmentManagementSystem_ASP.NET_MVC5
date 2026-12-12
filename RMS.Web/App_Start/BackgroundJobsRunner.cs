using System;
using System.Configuration;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Hosting;
using RMS.BLL.Services;
using RMS.DAL;
using RMS.DAL.UnitOfWork;

namespace RMS.Web
{
    public static class BackgroundJobsRunner
    {
        private static Timer _hourlyTimer;
        private static Timer _dailyAlertTimer;

        public static void Start()
        {
            _hourlyTimer = new Timer(_ => RunHourlyMaintenance(), null, TimeSpan.FromMinutes(1), TimeSpan.FromHours(1));
            _dailyAlertTimer = new Timer(_ => RunDailyJobAlerts(), null, TimeSpan.FromMinutes(5), TimeSpan.FromHours(24));
        }

        private static string GetConnStr()
        {
            return AppConfigHelper.Get("ConnectionStrings:DefaultConnection")
                ?? ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
                ?? "";
        }

        private static void RunHourlyMaintenance()
        {
            HostingEnvironment.QueueBackgroundWorkItem(_ =>
            {
                try
                {
                    using (var ctx = new AppDbContext(GetConnStr()))
                    using (var uow = new UnitOfWork(ctx))
                    {
                        var scheduler = new JobExpireScheduler(uow);
                        scheduler.ExpireOutdatedJobs();

                        var curation = new CurationService(uow);
                        curation.ExpireOutdatedPlacements();

                        var subscription = new SubscriptionService(uow, curation);
                        subscription.ExpireOutdatedSubscriptions();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("BackgroundJobsRunner hourly error: " + ex);
                }
            });
        }

        private static void RunDailyJobAlerts()
        {
            HostingEnvironment.QueueBackgroundWorkItem(async _ =>
            {
                try
                {
                    using (var ctx = new AppDbContext(GetConnStr()))
                    using (var uow = new UnitOfWork(ctx))
                    {
                        var baseUrl = AppConfigHelper.Get("App:BaseUrl") ?? "https://localhost:44328";
                        var alertService = new JobAlertService(uow, new EmailService());
                        await alertService.SendDailyJobAlertEmailsAsync(TimeSpan.FromHours(24), baseUrl);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("BackgroundJobsRunner daily alert error: " + ex);
                }
            });
        }
    }
}
