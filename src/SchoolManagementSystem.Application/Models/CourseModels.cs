namespace SchoolManagementSystem.Application.Models;

public record CourseDto(
    int Id,
    string Name,
    string Code,
    string Description,
    int DepartmentId,
    string DepartmentName,
    int Credits,
    int ClassCount,
    DateTime CreatedDate
);

public record CreateCourseRequest(string Name, string Code, string Description, int DepartmentId, int Credits);
public record UpdateCourseRequest(string Name, string Code, string Description, int DepartmentId, int Credits);