using System;
using System.Collections.Generic;
using RMS.BLL.DTOs;
using RMS.Web.ViewModels;

namespace RMS.Web.Areas.Employer.ViewModels
{
    public sealed class InterviewCalendarViewModel
    {
        public string CompanyName { get; set; }
        public DateTime InitialDate { get; set; } = DateTime.Today;
        public IReadOnlyList<CalendarEventViewModel> Events { get; set; } = Array.Empty<CalendarEventViewModel>();
        public IReadOnlyList<InterviewCalendarEventDto> UnscheduledEvents { get; set; } = Array.Empty<InterviewCalendarEventDto>();
    }
}
