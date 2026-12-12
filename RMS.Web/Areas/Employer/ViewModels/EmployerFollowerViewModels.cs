using System;
using System.Collections.Generic;
using RMS.Core.Entities;

namespace RMS.Web.Areas.Employer.ViewModels
{
    public class EmployerFollowerViewModel
    {
        public int CandidateId { get; set; }
        public string FullName { get; set; }
        public string Headline { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string AvatarUrl { get; set; }
        public bool JobSearchStatus { get; set; }
        public bool IsPublicProfile { get; set; }
        public DateTime FollowedAt { get; set; }
    }

    public sealed class EmployerFollowerProfileViewModel : EmployerFollowerViewModel
    {
        public decimal? DesiredSalaryMin { get; set; }
        public decimal? DesiredSalaryMax { get; set; }
        public string DesiredJobType { get; set; }
        public string DesiredProvince { get; set; }
        public string DesiredWard { get; set; }
        public string DesiredLocationName { get; set; }
        public string DesiredCategoryName { get; set; }
        public string CareerSummary { get; set; }
        public List<CandidateSkill> Skills { get; set; } = new();
        public List<CandidateExperience> Experiences { get; set; } = new();
        public List<CandidateEducation> Educations { get; set; } = new();
        public CandidateCv DefaultCv { get; set; }
    }
}
