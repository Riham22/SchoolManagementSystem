using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Assignments.Queries;

public record GetStudentAssignmentsQuery : IRequest<Result<List<StudentAssignmentDto>>>
{
    public int StudentId { get; init; }
    public int? ClassId { get; init; }
}

public class GetStudentAssignmentsQueryHandler : IRequestHandler<GetStudentAssignmentsQuery, Result<List<StudentAssignmentDto>>>
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly ISubmissionRepository _submissionRepository;

    public GetStudentAssignmentsQueryHandler(
        IAssignmentRepository assignmentRepository,
        ISubmissionRepository submissionRepository)
    {
        _assignmentRepository = assignmentRepository;
        _submissionRepository = submissionRepository;
    }

    public async Task<Result<List<StudentAssignmentDto>>> Handle(GetStudentAssignmentsQuery request, CancellationToken cancellationToken)
    {
        // Get student's classes and their assignments
        var classes = await _assignmentRepository.GetAllAsync(cancellationToken);

        if (request.ClassId.HasValue)
            classes = classes.Where(a => a.ClassId == request.ClassId.Value);

        var studentAssignments = new List<StudentAssignmentDto>();

        foreach (var assignment in classes)
        {
            var submission = await _submissionRepository.GetByStudentAndAssignmentAsync(
                request.StudentId, assignment.Id, cancellationToken);

            var studentAssignment = new StudentAssignmentDto(
                assignment.Id,
                assignment.ClassId,
                assignment.Class.Name,
                assignment.Title,
                assignment.Description,
                assignment.DueDate,
                assignment.CreatedByTeacher.User.Name,
                submission != null,
                submission?.SubmittedDate,
                submission?.Grade,
                submission?.Remarks,
                assignment.CreatedDate
            );

            studentAssignments.Add(studentAssignment);
        }

        return Result<List<StudentAssignmentDto>>.Success(studentAssignments);
    }
}