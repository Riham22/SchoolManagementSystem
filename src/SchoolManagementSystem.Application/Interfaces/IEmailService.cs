using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Interfaces;

public interface IEmailService
{
    Task<Result> SendEmailAsync(string to, string subject, string body, bool isHtml = false);
    Task<Result> SendEmailWithTemplateAsync(string to, string subject, string templateName, object model);
    Task<Result> SendBulkEmailAsync(IEnumerable<string> recipients, string subject, string body, bool isHtml = false);
}

public interface IEmailTemplateService
{
    Task<string> RenderTemplateAsync(string templateName, object model);
    string RenderWelcomeEmail(string name, string role);
    string RenderAssignmentCreatedEmail(string studentName, string assignmentTitle, DateTime dueDate);
    string RenderAssignmentGradedEmail(string studentName, string assignmentTitle, decimal grade);
    string RenderAttendanceAlertEmail(string studentName, string className, decimal attendancePercentage);
}