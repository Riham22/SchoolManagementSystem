using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Assignments.Queries;

public record GetAssignmentByIdQuery : IRequest<Result<AssignmentDto>>
{
    public int AssignmentId { get; init; }
}

public class GetAssignmentByIdQueryHandler : IRequestHandler<GetAssignmentByIdQuery, Result<AssignmentDto>>
{
    private readonly IAssignmentRepository _assignmentRepository;

    public GetAssignmentByIdQueryHandler(IAssignmentRepository assignmentRepository)
    {
        _assignmentRepository = assignmentRepository;
    }

    public async Task<Result<AssignmentDto>> Handle(GetAssignmentByIdQuery request, CancellationToken cancellationToken)
    {
        var assignment = await _assignmentRepository.GetWithDetailsAsync(request.AssignmentId, cancellationToken);

        if (assignment == null)
            return Result<AssignmentDto>.Failure("Assignment not found" );

        var assignmentDto = new AssignmentDto(
            assignment.Id,
            assignment.ClassId,
            assignment.Class.Name,
            assignment.Title,
            assignment.Description,
            assignment.DueDate,
            assignment.CreatedByTeacherId,
            assignment.CreatedByTeacher.User.Name,
            assignment.Submissions.Count,
            assignment.CreatedDate
        );

        return Result<AssignmentDto>.Success(assignmentDto);
    }
}