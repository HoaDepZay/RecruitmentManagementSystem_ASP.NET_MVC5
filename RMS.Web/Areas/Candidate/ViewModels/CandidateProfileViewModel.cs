using System.Collections.Generic;
using RMS.Core.Entities;
using RMS.Web.ViewModels;

namespace RMS.Web.Areas.Candidate.ViewModels
{
    public class ProfileMissingItem
    {
        public string Label { get; set; }
        public string TargetId { get; set; }
        public string ActionUrl { get; set; }
    }

    public class CandidateProfileViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string AvatarUrl { get; set; }
        public string Headline { get; set; }
        public bool JobSearchStatus { get; set; }
        public bool IsPublicProfile { get; set; }

        // Kỳ vọng nghề nghiệp (Career Expectation)
        public decimal? DesiredSalaryMin { get; set; }
        public decimal? DesiredSalaryMax { get; set; }
        public string DesiredJobType { get; set; }
        public int? DesiredLocationId { get; set; }
        public string DesiredProvince { get; set; }
        public string DesiredWard { get; set; }
        public int? DesiredCategoryId { get; set; }
        public int? DesiredSubCategoryId { get; set; }
        public string CareerSummary { get; set; }

        // Mức độ hoàn thành hồ sơ
        public int ProfileCompletionPercent { get; set; }
        public List<ProfileMissingItem> MissingFields { get; set; } = new List<ProfileMissingItem>();

        // Extracted / Related data
        public List<CandidateCv> Cvs { get; set; } = new List<CandidateCv>();
        public List<CandidateSkill> Skills { get; set; } = new List<CandidateSkill>();
        public List<CandidateExperience> Experiences { get; set; } = new List<CandidateExperience>();
        public List<CandidateEducation> Educations { get; set; } = new List<CandidateEducation>();

        // Master data select items
        public List<LocationSelectItem> Locations { get; set; } = new List<LocationSelectItem>();
        public List<CategorySelectItem> Categories { get; set; } = new List<CategorySelectItem>();
        public List<SubCategory> SubCategories { get; set; } = new List<SubCategory>();

        // Helper form fields
        public string SkillsString { get; set; }
        public string Summary { get; set; }
    }
}
