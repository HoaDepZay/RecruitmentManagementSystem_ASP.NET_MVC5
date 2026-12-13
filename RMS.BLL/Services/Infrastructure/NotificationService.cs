using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public NotificationService(IUnitOfWork unitOfWork, IRealtimeNotifier realtimeNotifier = null)
        {
            _unitOfWork = unitOfWork;
            _realtimeNotifier = realtimeNotifier;
        }

        public async Task CreateUserNotificationAsync(int userId, string title, string content, string linkUrl = null)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(title)) return;

            var notification = new Notification
            {
                UserId = userId,
                Title = title.Trim(),
                Content = (content ?? string.Empty).Trim(),
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            _unitOfWork.Notifications.Add(notification);
            _unitOfWork.Complete();

            if (_realtimeNotifier != null)
            {
                try
                {
                    await _realtimeNotifier.NotifyUserAsync(userId, new
                    {
                        id = notification.Id,
                        title = notification.Title,
                        content = notification.Content,
                        isRead = false,
                        createdAt = notification.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                        timeAgo = "Vừa xong",
                        linkUrl = linkUrl
                    });
                }
                catch
                {
                    // Non-blocking realtime dispatch failure
                }
            }
        }

        public async Task CreateCompanyNotificationAsync(int companyId, string title, string content, string linkUrl = null)
        {
            if (companyId <= 0 || string.IsNullOrWhiteSpace(title)) return;

            var memberUserIds = _unitOfWork.CompanyMembers.GetAll()
                .Where(m => m.CompanyId == companyId)
                .Select(m => m.UserId)
                .Distinct()
                .ToList();

            if (!memberUserIds.Any()) return;

            var now = DateTime.Now;
            var createdNotifications = new List<Notification>();

            foreach (var memberUserId in memberUserIds)
            {
                var notification = new Notification
                {
                    UserId = memberUserId,
                    Title = title.Trim(),
                    Content = (content ?? string.Empty).Trim(),
                    IsRead = false,
                    CreatedAt = now
                };
                _unitOfWork.Notifications.Add(notification);
                createdNotifications.Add(notification);
            }

            _unitOfWork.Complete();

            if (_realtimeNotifier != null)
            {
                try
                {
                    var sampleId = createdNotifications.FirstOrDefault()?.Id ?? 0;
                    await _realtimeNotifier.NotifyCompanyAsync(companyId, new
                    {
                        id = sampleId,
                        title = title.Trim(),
                        content = (content ?? string.Empty).Trim(),
                        isRead = false,
                        createdAt = now.ToString("dd/MM/yyyy HH:mm"),
                        timeAgo = "Vừa xong",
                        linkUrl = linkUrl
                    });
                }
                catch
                {
                    // Non-blocking realtime dispatch failure
                }
            }
        }

        public Task<NotificationSummaryDto> GetUserNotificationsAsync(int userId, int take = 15)
        {
            if (userId <= 0)
            {
                return Task.FromResult(new NotificationSummaryDto());
            }

            var allUserNotifications = _unitOfWork.Notifications.GetAll()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            var unreadCount = allUserNotifications.Count(n => !n.IsRead);

            var items = allUserNotifications
                .Take(take)
                .Select(n => new NotificationItemDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = n.Content,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                    TimeAgo = FormatTimeAgo(n.CreatedAt)
                })
                .ToList();

            return Task.FromResult(new NotificationSummaryDto
            {
                UnreadCount = unreadCount,
                Items = items
            });
        }

        public Task<int> GetUnreadCountAsync(int userId)
        {
            if (userId <= 0) return Task.FromResult(0);
            var count = _unitOfWork.Notifications.GetAll().Count(n => n.UserId == userId && !n.IsRead);
            return Task.FromResult(count);
        }

        public Task<bool> MarkAsReadAsync(int notificationId, int userId)
        {
            var notification = _unitOfWork.Notifications.GetById(notificationId);
            if (notification == null || notification.UserId != userId)
            {
                return Task.FromResult(false);
            }

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                _unitOfWork.Notifications.Update(notification);
                _unitOfWork.Complete();
            }

            return Task.FromResult(true);
        }

        public Task<int> MarkAllAsReadAsync(int userId)
        {
            var unread = _unitOfWork.Notifications.GetAll()
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToList();

            if (!unread.Any()) return Task.FromResult(0);

            foreach (var n in unread)
            {
                n.IsRead = true;
                _unitOfWork.Notifications.Update(n);
            }

            _unitOfWork.Complete();
            return Task.FromResult(unread.Count);
        }

        private static string FormatTimeAgo(DateTime createdAt)
        {
            var span = DateTime.Now - createdAt;
            if (span.TotalMinutes < 1) return "Vừa xong";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} phút trước";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours} giờ trước";
            if (span.TotalDays < 7) return $"{(int)span.TotalDays} ngày trước";
            return createdAt.ToString("dd/MM/yyyy HH:mm");
        }
    }
}
