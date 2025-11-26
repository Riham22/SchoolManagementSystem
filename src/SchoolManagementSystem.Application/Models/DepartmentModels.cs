namespace SchoolManagementSystem.Application.Models;

public record DepartmentDto(
    int Id,
    string Name,
    string Description,
    int? HeadOfDepartmentId,
    string HeadOfDepartmentName,
    int CourseCount,
    int TeacherCount,
    DateTime CreatedDate
);

public record CreateDepartmentRequest(string Name, string Description, int? HeadOfDepartmentId);
public record UpdateDepartmentRequest(string Name, string Description, int? HeadOfDepartmentId);