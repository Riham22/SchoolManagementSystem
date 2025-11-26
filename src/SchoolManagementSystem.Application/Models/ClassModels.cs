namespace SchoolManagementSystem.Application.Models;

public record ClassDto(
    int Id,
    string Name,
    int CourseId,
    string CourseName,
    int TeacherId,
    string TeacherName,
    string Semester,
    DateOnly StartDate,
    DateOnly EndDate,
    bool IsActive,
    int StudentCount,
    DateTime CreatedDate
);

public record CreateClassRequest(string Name, int CourseId, string Semester, DateOnly StartDate, DateOnly EndDate);
public record UpdateClassRequest(string Name, string Semester, DateOnly StartDate, DateOnly EndDate, bool IsActive);