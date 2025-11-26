using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.Interfaces;

public record NotificationMessage
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public UserRole? RecipientRole { get; set; }
    public int? RecipientId { get; set; }
    public NotificationType Type { get; set; }
    public Dictionary<string, object>? Data { get; set; }
}

public enum NotificationType
{
    Information,
    Warning,
    Success,
    Error,
    AssignmentCreated,
    AssignmentGraded,
    AttendanceAlert,
    SystemAnnouncement
}

public interface INotificationService
{
    Task<Result> SendNotificationAsync(NotificationMessage message);
    Task<Result> SendBulkNotificationAsync(IEnumerable<NotificationMessage> messages);
    Task<Result> MarkAsReadAsync(int notificationId);
    Task<Result> MarkAllAsReadAsync(int userId);
    Task<Result<List<Notification>>> GetUserNotificationsAsync(int userId, bool unreadOnly = false);
    Task<Result<int>> GetUnreadCountAsync(int userId);
}

public interface IPushNotificationService
{
    Task<Result> SendPushNotificationAsync(string deviceToken, string title, string body, Dictionary<string, object>? data = null);
    Task<Result> SubscribeToTopicAsync(string deviceToken, string topic);
    Task<Result> UnsubscribeFromTopicAsync(string deviceToken, string topic);
}