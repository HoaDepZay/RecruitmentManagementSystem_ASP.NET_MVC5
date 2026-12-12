using System.Web.Mvc;

namespace RMS.Web.Areas.Candidate
{
    public class CandidateAreaRegistration : AreaRegistration
    {
        public override string AreaName => "Candidate";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Candidate_default",
                "Candidate/{controller}/{action}/{id}",
                new { controller = "Dashboard", action = "Index", id = UrlParameter.Optional },
                new[] { "RMS.Web.Areas.Candidate.Controllers" }
            );
        }
    }
}
