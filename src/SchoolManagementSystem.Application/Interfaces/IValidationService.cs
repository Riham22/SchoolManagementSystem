using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Interfaces;

public interface IValidationService
{
    Task<Result> ValidateUserCreationAsync(CreateUserRequest request);
    Task<Result> ValidateDepartmentCreationAsync(CreateDepartmentRequest request);
    Task<Result> ValidateCourseCreationAsync(CreateCourseRequest request);
    Task<Result> ValidateClassCreationAsync(CreateClassRequest request);
    Task<Result> ValidateAssignmentCreationAsync(CreateAssignmentRequest request);
    Task<Result> ValidateAttendanceMarkingAsync(MarkAttendanceRequest request);
}

public interface IBusinessRuleService
{
    Task<bool> CanTeacherManageClassAsync(int teacherId, int classId);
    Task<bool> CanTeacherGradeAssignmentAsync(int teacherId, int assignmentId);
    Task<bool> CanStudentSubmitAssignmentAsync(int studentId, int assignmentId);
    Task<bool> IsStudentEnrolledInClassAsync(int studentId, int classId);
    Task<bool> IsAssignmentDueDateValidAsync(DateTime dueDate);
    Task<bool> IsDepartmentNameUniqueAsync(string name, int? excludeId = null);
    Task<bool> IsCourseCodeUniqueAsync(string code, int departmentId, int? excludeId = null);
}