using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Assignments.Commands;

public record CreateAssignmentCommand : IRequest<Result<AssignmentDto>>
{
    public int ClassId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime DueDate { get; init; }
    public int CreatedByTeacherId { get; init; }
}