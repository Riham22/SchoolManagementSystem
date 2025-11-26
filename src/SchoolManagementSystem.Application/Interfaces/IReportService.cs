using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Interfaces;

public record ReportRequest
{
    public string ReportType { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int? DepartmentId { get; set; }
    public int? CourseId { get; set; }
    public int? ClassId { get; set; }
    public string Format { get; set; } = "PDF";
}

public record ReportResult
{
    public bool Success { get; set; }
    public byte[]? Data { get; set; }
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public string? ErrorMessage { get; set; }
}

public interface IReportService
{
    Task<ReportResult> GenerateAttendanceReportAsync(ReportRequest request);
    Task<ReportResult> GenerateGradeReportAsync(ReportRequest request);
    Task<ReportResult> GenerateStudentProgressReportAsync(int studentId, DateOnly startDate, DateOnly endDate);
    Task<ReportResult> GenerateTeacherPerformanceReportAsync(int teacherId, DateOnly startDate, DateOnly endDate);
    Task<ReportResult> GenerateDepartmentReportAsync(int departmentId, DateOnly startDate, DateOnly endDate);
}

public interface IExcelExportService
{
    Task<byte[]> ExportAttendanceToExcelAsync(int classId, DateOnly startDate, DateOnly endDate);
    Task<byte[]> ExportGradesToExcelAsync(int classId);
    Task<byte[]> ExportStudentsToExcelAsync(int? departmentId = null);
    Task<byte[]> ExportTeachersToExcelAsync(int? departmentId = null);
}