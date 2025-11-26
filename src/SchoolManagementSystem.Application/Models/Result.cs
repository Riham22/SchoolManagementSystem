using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.Models;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }

    public Result(bool isSuccess, T? value, string? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public static Result<T> Success(T value) => new Result<T>(true, value, null);
    public static Result<T> Failure(string error) => new Result<T>(false, default, error);
}

public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }

    public Result(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new Result(true, null);
    public static Result Failure(string error) => new Result(false, error);


    public record CreateDepartmentRequest(string Name, string Description, int? HeadOfDepartmentId);
    public record UpdateDepartmentRequest(string Name, string Description, int? HeadOfDepartmentId);

    public record CreateCourseRequest(string Name, string Code, string Description, int DepartmentId, int Credits);
    public record UpdateCourseRequest(string Name, string Code, string Description, int DepartmentId, int Credits);

    public record CreateClassRequest(string Name, int CourseId, string Semester, DateOnly StartDate, DateOnly EndDate);
    public record UpdateClassRequest(string Name, string Semester, DateOnly StartDate, DateOnly EndDate, bool IsActive);

    public record MarkAttendanceRequest(int ClassId, int StudentId, DateOnly Date, AttendanceStatus Status);
    public record MarkBulkAttendanceRequest(int ClassId, DateOnly Date, List<AttendanceRecord> AttendanceRecords);
    public record AttendanceRecord(int StudentId, AttendanceStatus Status);

    public record CreateAssignmentRequest(int ClassId, string Title, string Description, DateTime DueDate);
    public record SubmitAssignmentRequest(string FileUrl);
    public record GradeSubmissionRequest(decimal Grade, string? Remarks);

    public record RefreshTokenRequest(string Token, string RefreshToken);
}