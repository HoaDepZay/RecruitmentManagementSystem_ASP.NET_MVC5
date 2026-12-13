using System;
using System.Collections.Generic;
using RMS.Core.Entities;

namespace RMS.Web.Areas.Employer.ViewModels
{
    public class EmployerCandidateDetailViewModel
    {
        // Application info
        public int ApplicationId { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string ApplicationStatus { get; set; }
        public DateTime? InterviewTime { get; set; }
        public RMS.BLL.DTOs.JobOfferDetailDto LatestOffer { get; set; }
        public DateTime AppliedAt { get; set; }
        public string CoverLetter { get; set; }
        public string EmployerNote { get; set; }
        public string CompanyAddress { get; set; }

        // Applied CV
        public int AppliedCvId { get; set; }
        public string AppliedCvName { get; set; }
        public string AppliedCvUrl { get; set; }

        // Candidate full profile
        public int CandidateId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string AvatarUrl { get; set; }
        public string Headline { get; set; }
        public bool JobSearchStatus { get; set; }
        public bool IsPublicProfile { get; set; }

        // Career expectation
        public decimal? DesiredSalaryMin { get; set; }
        public decimal? DesiredSalaryMax { get; set; }
        public string DesiredJobType { get; set; }
        public string DesiredProvince { get; set; }
        public string DesiredWard { get; set; }
        public string DesiredLocationName { get; set; }
        public string DesiredCategoryName { get; set; }
        public string CareerSummary { get; set; }

        // Collections
        public List<CandidateSkill> Skills { get; set; } = new List<CandidateSkill>();
        public List<CandidateExperience> Experiences { get; set; } = new List<CandidateExperience>();
        public List<CandidateEducation> Educations { get; set; } = new List<CandidateEducation>();
        public List<CandidateCv> AllCvs { get; set; } = new List<CandidateCv>();
    }
}
