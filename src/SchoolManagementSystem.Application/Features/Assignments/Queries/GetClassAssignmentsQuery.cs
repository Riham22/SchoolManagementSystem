using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Assignments.Queries;

public record GetClassAssignmentsQuery : IRequest<Result<List<AssignmentDto>>>
{
    public int ClassId { get; init; }
}

public class GetClassAssignmentsQueryHandler : IRequestHandler<GetClassAssignmentsQuery, Result<List<AssignmentDto>>>
{
    private readonly IAssignmentRepository _assignmentRepository;

    public GetClassAssignmentsQueryHandler(IAssignmentRepository assignmentRepository)
    {
        _assignmentRepository = assignmentRepository;
    }

    public async Task<Result<List<AssignmentDto>>> Handle(GetClassAssignmentsQuery request, CancellationToken cancellationToken)
    {
        var assignments = await _assignmentRepository.GetByClassIdAsync(request.ClassId, cancellationToken);

        var assignmentDtos = assignments.Select(a => new AssignmentDto(
            a.Id,
            a.ClassId,
            a.Class.Name,
            a.Title,
            a.Description,
            a.DueDate,
            a.CreatedByTeacherId,
            a.CreatedByTeacher.User.Name,
            a.Submissions.Count,
            a.CreatedDate
        )).ToList();

        return Result<List<AssignmentDto>>.Success(assignmentDtos);
    }
}