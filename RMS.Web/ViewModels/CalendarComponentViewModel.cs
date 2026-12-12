using System;
using System.Collections.Generic;

namespace RMS.Web.ViewModels
{
    public sealed class CalendarComponentViewModel
    {
        public IReadOnlyList<CalendarEventViewModel> Events { get; set; } = Array.Empty<CalendarEventViewModel>();
        public DateTime InitialDate { get; set; } = DateTime.Today;
    }
}
