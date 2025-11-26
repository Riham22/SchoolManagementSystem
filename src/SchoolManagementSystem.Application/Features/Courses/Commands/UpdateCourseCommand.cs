using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Courses.Commands;

public record UpdateCourseCommand : IRequest<Result<CourseDto>>
{
    public int CourseId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int DepartmentId { get; init; }
    public int Credits { get; init; }
}