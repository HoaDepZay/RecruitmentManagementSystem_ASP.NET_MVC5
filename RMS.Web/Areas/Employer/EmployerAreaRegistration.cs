using System.Web.Mvc;

namespace RMS.Web.Areas.Employer
{
    public class EmployerAreaRegistration : AreaRegistration
    {
        public override string AreaName => "Employer";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Employer_root",
                "Employer",
                new { controller = "Dashboard", action = "Index" },
                new[] { "RMS.Web.Areas.Employer.Controllers" }
            );

            context.MapRoute(
                "Employer_create_job",
                "Employer/CreateJob",
                new { controller = "Employer", action = "CreateJob" },
                new[] { "RMS.Web.Areas.Employer.Controllers" }
            );

            context.MapRoute(
                "Employer_candidates_alias",
                "Employer/Candidates",
                new { controller = "Application", action = "Index" },
                new[] { "RMS.Web.Areas.Employer.Controllers" }
            );

            context.MapRoute(
                "Employer_candidate_profile_alias",
                "Candidate/Profile/{candidateId}",
                new { controller = "Followers", action = "Profile" },
                new { candidateId = @"\d+" },
                new[] { "RMS.Web.Areas.Employer.Controllers" }
            );

            context.MapRoute(
                "Employer_default",
                "Employer/{controller}/{action}/{id}",
                new { controller = "Dashboard", action = "Index", id = UrlParameter.Optional },
                new[] { "RMS.Web.Areas.Employer.Controllers" }
            );
        }
    }
}
