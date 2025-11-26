namespace SchoolManagementSystem.Application.Models;

public record AssignmentDto(
    int Id,
    int ClassId,
    string ClassName,
    string Title,
    string Description,
    DateTime DueDate,
    int CreatedByTeacherId,
    string CreatedByTeacherName,
    int SubmissionCount,
    DateTime CreatedDate
);

public record StudentAssignmentDto(
    int AssignmentId,
    int ClassId,
    string ClassName,
    string Title,
    string Description,
    DateTime DueDate,
    string TeacherName,
    bool IsSubmitted,
    DateTime? SubmittedDate,
    decimal? Grade,
    string? Remarks,
    DateTime CreatedDate
);

public record SubmissionDto(
    int Id,
    int AssignmentId,
    string AssignmentTitle,
    int StudentId,
    string StudentName,
    DateTime SubmittedDate,
    string FileUrl,
    decimal? Grade,
    string? Remarks,
    int? GradedByTeacherId,
    string? GradedByTeacherName,
    DateTime CreatedDate
);

public record CreateAssignmentRequest(int ClassId, string Title, string Description, DateTime DueDate);
public record SubmitAssignmentRequest(string FileUrl);
public record GradeSubmissionRequest(decimal Grade, string? Remarks);