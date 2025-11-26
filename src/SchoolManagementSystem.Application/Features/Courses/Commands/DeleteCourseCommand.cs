using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Courses.Commands;

public record DeleteCourseCommand : IRequest<Result>
{
    public int CourseId { get; init; }
}