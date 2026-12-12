using System;
using System.Collections.Generic;

namespace RMS.BLL.DTOs
{
    public class NotificationItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string TimeAgo { get; set; }
    }

    public class NotificationSummaryDto
    {
        public int UnreadCount { get; set; }
        public List<NotificationItemDto> Items { get; set; } = new List<NotificationItemDto>();
    }
}
