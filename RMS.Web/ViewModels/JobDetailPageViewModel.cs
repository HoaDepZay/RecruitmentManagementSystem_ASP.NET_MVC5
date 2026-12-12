using System.Collections.Generic;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Web.ViewComponents;

namespace RMS.Web.ViewModels
{
    public class JobDetailPageViewModel
    {
        public JobDetailDto Job { get; set; }
        public List<CandidateCv> CandidateCvs { get; set; } = new List<CandidateCv>();
        public List<Location> Locations { get; set; } = new List<Location>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<JobCardModel> RelatedJobs { get; set; } = new List<JobCardModel>();
    }
}
