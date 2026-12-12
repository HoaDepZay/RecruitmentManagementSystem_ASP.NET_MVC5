using System;

namespace RMS.BLL.DTOs
{
    public sealed class InterviewCalendarEventDto
    {
        public int ApplicationId { get; set; }
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string CandidateEmail { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public DateTime? StartsAt { get; set; }
        public string InterviewType { get; set; }
        public string InterviewLocation { get; set; }
        public string Note { get; set; }
    }
}
