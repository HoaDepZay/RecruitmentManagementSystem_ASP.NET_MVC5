using System;

namespace RMS.Web.Areas.Employer.ViewModels
{
    public class EmployerRecentApplicationItem
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string CandidateName { get; set; }
        public string Status { get; set; }
        public DateTime AppliedAt { get; set; }
    }
}
