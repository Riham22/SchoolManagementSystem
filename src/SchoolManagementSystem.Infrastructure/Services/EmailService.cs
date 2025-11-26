using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result> SendEmailAsync(string to, string subject, string body, bool isHtml = false)
    {
        try
        {
            var smtpSettings = _configuration.GetSection("EmailSettings");
            var fromEmail = smtpSettings["SenderEmail"];
            var fromName = smtpSettings["SenderName"];

            using var client = CreateSmtpClient();
            using var message = new MailMessage
            {
                From = new MailAddress(fromEmail!, fromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };

            message.To.Add(to);

            await client.SendMailAsync(message);

            _logger.LogInformation("Email sent successfully to {To}", to);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To}", to);
            return Result.Failure($"Failed to send email: {ex.Message}");
        }
    }

    public async Task<Result> SendEmailWithTemplateAsync(string to, string subject, string templateName, object model)
    {
       
        var template = RenderTemplate(templateName, model);
        return await SendEmailAsync(to, subject, template, true);
    }

    public async Task<Result> SendBulkEmailAsync(IEnumerable<string> recipients, string subject, string body, bool isHtml = false)
    {
        var results = new List<Result>();

        foreach (var recipient in recipients)
        {
            var result = await SendEmailAsync(recipient, subject, body, isHtml);
            results.Add(result);
        }

        var failedCount = results.Count(r => !r.IsSuccess);
        if (failedCount > 0)
        {
            return Result.Failure($"{failedCount} emails failed to send");
        }

        return Result.Success();
    }

    private SmtpClient CreateSmtpClient()
    {
        var smtpSettings = _configuration.GetSection("EmailSettings");

        return new SmtpClient(smtpSettings["SmtpServer"])
        {
            Port = int.Parse(smtpSettings["Port"]!),
            Credentials = new NetworkCredential(smtpSettings["Username"], smtpSettings["Password"]),
            EnableSsl = bool.Parse(smtpSettings["EnableSsl"]!)
        };
    }

    private string RenderTemplate(string templateName, object model)
    {

        return templateName switch
        {
            "Welcome" => RenderWelcomeEmail(model),
            "AssignmentCreated" => RenderAssignmentCreatedEmail(model),
            "AssignmentGraded" => RenderAssignmentGradedEmail(model),
            _ => "Template not found"
        };
    }

    private string RenderWelcomeEmail(object model)
    {
        dynamic m = model;
        return $@"
            <h1>Welcome to School Management System, {m.Name}!</h1>
            <p>Your account has been created successfully with role: {m.Role}</p>
            <p>You can now login to the system using your credentials.</p>
        ";
    }

    private string RenderAssignmentCreatedEmail(object model)
    {
        dynamic m = model;
        return $@"
            <h1>New Assignment: {m.AssignmentTitle}</h1>
            <p>Dear {m.StudentName},</p>
            <p>A new assignment has been created for your class.</p>
            <p><strong>Due Date:</strong> {m.DueDate:yyyy-MM-dd}</p>
            <p>Please submit your assignment before the due date.</p>
        ";
    }

    private string RenderAssignmentGradedEmail(object model)
    {
        dynamic m = model;
        return $@"
            <h1>Assignment Graded: {m.AssignmentTitle}</h1>
            <p>Dear {m.StudentName},</p>
            <p>Your assignment has been graded.</p>
            <p><strong>Grade:</strong> {m.Grade}</p>
            <p><strong>Remarks:</strong> {m.Remarks ?? "No remarks"}</p>
        ";
    }
}