using Microsoft.AspNetCore.Http;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Interfaces;

public record FileUploadResult
{
    public bool Success { get; set; }
    public string? FileUrl { get; set; }
    public string? FileName { get; set; }
    public long FileSize { get; set; }
    public string? ErrorMessage { get; set; }
}

public interface IFileService
{
    Task<FileUploadResult> UploadFileAsync(IFormFile file, string containerName, string? fileName = null);
    Task<FileUploadResult> UploadAssignmentFileAsync(IFormFile file, int assignmentId, int studentId);
    Task<Result> DeleteFileAsync(string fileUrl);
    Task<bool> FileExistsAsync(string fileUrl);
    Task<Stream?> GetFileStreamAsync(string fileUrl);
    Task<string> GeneratePreSignedUrlAsync(string fileUrl, TimeSpan expiry);
}

public interface IFileValidationService
{
    bool ValidateFileSize(IFormFile file, long maxSizeInBytes);
    bool ValidateFileExtension(IFormFile file, string[] allowedExtensions);
    bool ValidateFileSignature(IFormFile file, string[] allowedSignatures);
    Result ValidateAssignmentFile(IFormFile file);
}