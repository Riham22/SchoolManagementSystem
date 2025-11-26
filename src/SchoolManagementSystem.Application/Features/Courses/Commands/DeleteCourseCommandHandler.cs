using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Courses.Commands;

public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, Result>
{
    private readonly ICourseRepository _courseRepository;

    public DeleteCourseCommandHandler(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<Result> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetWithDetailsAsync(request.CourseId, cancellationToken);
        if (course == null)
        {
            return Result.Failure("Course not found.");
        }

        // Check if course has classes
        if (course.Classes.Any())
        {
            return Result.Failure("Cannot delete course that has classes. Please delete the classes first.");
        }

        await _courseRepository.DeleteAsync(course, cancellationToken);
        return Result.Success();
    }
}