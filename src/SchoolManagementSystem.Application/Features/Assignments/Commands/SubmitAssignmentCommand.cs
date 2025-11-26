using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Assignments.Commands;

public record SubmitAssignmentCommand : IRequest<Result<SubmissionDto>>
{
    public int AssignmentId { get; init; }
    public int StudentId { get; init; }
    public string FileUrl { get; init; } = string.Empty;
    public DateTime SubmittedDate { get; init; }
}