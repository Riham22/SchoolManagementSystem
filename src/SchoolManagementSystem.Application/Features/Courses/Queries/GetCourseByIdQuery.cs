using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Courses.Queries;

public record GetCourseByIdQuery : IRequest<Result<CourseDto>>
{
    public int CourseId { get; init; }
}

public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, Result<CourseDto>>
{
    private readonly ICourseRepository _courseRepository;

    public GetCourseByIdQueryHandler(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<Result<CourseDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetWithDetailsAsync(request.CourseId, cancellationToken);

        if (course == null)
            return Result<CourseDto>.Failure("Course not found" );

        var courseDto = new CourseDto(
            course.Id,
            course.Name,
            course.Code,
            course.Description,
            course.DepartmentId,
            course.Department.Name,
            course.Credits,
            course.Classes.Count,
            course.CreatedDate
        );

        return Result<CourseDto>.Success(courseDto);
    }
}