using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Interfaces;

public record SmsMessage
{
    public string To { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string? From { get; set; }
}

public interface ISmsService
{
    Task<Result> SendSmsAsync(SmsMessage message);
    Task<Result> SendBulkSmsAsync(IEnumerable<SmsMessage> messages);
    Task<Result> SendAttendanceAlertAsync(string phoneNumber, string studentName, string className, decimal attendancePercentage);
    Task<Result> SendAssignmentReminderAsync(string phoneNumber, string studentName, string assignmentTitle, DateTime dueDate);
}

public interface ISmsTemplateService
{
    string RenderAttendanceAlertTemplate(string studentName, string className, decimal attendancePercentage);
    string RenderAssignmentReminderTemplate(string studentName, string assignmentTitle, DateTime dueDate);
    string RenderGradeNotificationTemplate(string studentName, string assignmentTitle, decimal grade);
}