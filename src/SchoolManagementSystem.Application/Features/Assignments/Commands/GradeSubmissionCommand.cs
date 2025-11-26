using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Assignments.Commands;

public record GradeSubmissionCommand : IRequest<Result<SubmissionDto>>
{
    public int SubmissionId { get; init; }
    public decimal Grade { get; init; }
    public string? Remarks { get; init; }
    public int GradedByTeacherId { get; init; }
}