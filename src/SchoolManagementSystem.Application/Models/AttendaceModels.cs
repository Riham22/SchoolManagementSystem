using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.Models;

public record AttendanceDto(
    int Id,
    int ClassId,
    string ClassName,
    int StudentId,
    string StudentName,
    DateOnly Date,
    AttendanceStatus Status,
    int MarkedByTeacherId,
    string MarkedByTeacherName,
    DateTime CreatedDate
);

public record ClassAttendanceSummaryDto(
    int ClassId,
    string ClassName,
    DateOnly StartDate,
    DateOnly EndDate,
    List<StudentAttendanceSummaryDto> StudentSummaries,
    int TotalPresent,
    int TotalAbsent,
    int TotalLate,
    decimal AverageAttendancePercentage
);

public record StudentAttendanceSummaryDto(
    int StudentId,
    int Present,
    int Absent,
    int Late,
    decimal AttendancePercentage
);

public record MarkAttendanceRequest(int ClassId, int StudentId, DateOnly Date, AttendanceStatus Status);
public record MarkBulkAttendanceRequest(int ClassId, DateOnly Date, List<AttendanceRecord> AttendanceRecords);
public record AttendanceRecord(int StudentId, AttendanceStatus Status);