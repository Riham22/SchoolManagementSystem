using Microsoft.AspNetCore.Http;

namespace SchoolManagementSystem.Shared.DTOs;

public class FileUploadDto
{
    public IFormFile File { get; set; } = null!;
    public string? CustomFileName { get; set; }
    public string? ContainerName { get; set; }
    public Dictionary<string, string>? Metadata { get; set; }
}

public class FileUploadResultDto
{
    public bool Success { get; set; }
    public string? FileUrl { get; set; }
    public string? FileName { get; set; }
    public string? OriginalFileName { get; set; }
    public long FileSize { get; set; }
    public string? ContentType { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

public class FileDownloadDto
{
    public Stream Content { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public long FileSize { get; set; }
    public DateTime LastModified { get; set; }
}