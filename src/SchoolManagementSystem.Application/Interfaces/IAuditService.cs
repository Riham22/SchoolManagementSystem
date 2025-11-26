namespace SchoolManagementSystem.Application.Interfaces;

public record AuditEntry
{
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? AffectedColumns { get; set; }
    public string? UserId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? IpAddress { get; set; }
}

public interface IAuditService
{
    Task LogAsync(AuditEntry entry);
    Task LogUserLoginAsync(int userId, string ipAddress);
    Task LogUserLogoutAsync(int userId);
    Task LogEntityCreationAsync(string entityType, string entityId, string? userId = null);
    Task LogEntityUpdateAsync(string entityType, string entityId, string oldValues, string newValues, string? userId = null);
    Task LogEntityDeletionAsync(string entityType, string entityId, string? userId = null);
    Task<IEnumerable<AuditEntry>> GetAuditLogsAsync(string entityType, string entityId, DateTime? startDate = null, DateTime? endDate = null);
}