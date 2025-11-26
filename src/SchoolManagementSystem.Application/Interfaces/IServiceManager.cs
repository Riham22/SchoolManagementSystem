namespace SchoolManagementSystem.Application.Interfaces;

public interface IServiceManager
{
    IAuthService AuthService { get; }
    IEmailService EmailService { get; }
    IFileService FileService { get; }
    INotificationService NotificationService { get; }
    ICacheService CacheService { get; }
    IReportService ReportService { get; }
    IStatisticsService StatisticsService { get; }
    IValidationService ValidationService { get; }
    IBusinessRuleService BusinessRuleService { get; }
    IDateTimeService DateTimeService { get; }
    IAuditService AuditService { get; }


    IPaymentService? PaymentService { get; }
    ISmsService? SmsService { get; }
}