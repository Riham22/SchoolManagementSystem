using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Classes.Commands;

public record CreateClassCommand : IRequest<Result<ClassDto>>
{
    public string Name { get; init; } = string.Empty;
    public int CourseId { get; init; }
    public int TeacherId { get; init; }
    public string Semester { get; init; } = string.Empty;
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
}