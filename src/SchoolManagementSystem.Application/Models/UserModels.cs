namespace SchoolManagementSystem.Application.Models;

public record TeacherDto(
    int Id,
    int UserId,
    string Name,
    string Email,
    string EmployeeId,
    int? DepartmentId,
    string DepartmentName,
    int ClassCount,
    int AssignmentCount,
    DateTime CreatedDate
);

public record StudentDto(
    int Id,
    int UserId,
    string Name,
    string Email,
    string StudentId,
    DateOnly EnrollmentDate,
    int ClassCount,
    DateTime CreatedDate
);