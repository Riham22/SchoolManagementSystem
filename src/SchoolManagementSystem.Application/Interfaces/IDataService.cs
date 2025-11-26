using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Interfaces;

public interface IStatisticsService
{
    Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();
    Task<TeacherStatisticsDto> GetTeacherStatisticsAsync(int teacherId);
    Task<StudentStatisticsDto> GetStudentStatisticsAsync(int studentId);
    Task<DepartmentStatisticsDto> GetDepartmentStatisticsAsync(int departmentId);
}

public interface ISeedService
{
    Task<Result> SeedDefaultDataAsync();
    Task<Result> SeedTestDataAsync();
    Task<Result> ClearTestDataAsync();
}

public interface IDataExportService
{
    Task<Result<byte[]>> ExportToCsvAsync<T>(IEnumerable<T> data);
    Task<Result<byte[]>> ExportToJsonAsync<T>(IEnumerable<T> data);
    Task<Result<string>> GenerateDataDumpAsync();
}