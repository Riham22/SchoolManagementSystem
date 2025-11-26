using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Classes.Commands;

public record UpdateClassCommand : IRequest<Result<ClassDto>>
{
    public int ClassId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Semester { get; init; } = string.Empty;
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public bool IsActive { get; init; }
}