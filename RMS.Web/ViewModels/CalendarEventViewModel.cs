using System;

namespace RMS.Web.ViewModels
{
    public sealed class CalendarEventViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Url { get; set; }
        public DateTime StartsAt { get; set; }
    }
}
