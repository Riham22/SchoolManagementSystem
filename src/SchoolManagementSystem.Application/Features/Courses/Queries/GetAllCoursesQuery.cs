using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Courses.Queries;

public record GetAllCoursesQuery : IRequest<Result<List<CourseDto>>>;

public class GetAllCoursesQueryHandler : IRequestHandler<GetAllCoursesQuery, Result<List<CourseDto>>>
{
    private readonly ICourseRepository _courseRepository;

    public GetAllCoursesQueryHandler(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<Result<List<CourseDto>>> Handle(GetAllCoursesQuery request, CancellationToken cancellationToken)
    {
        var courses = await _courseRepository.GetAllWithDetailsAsync(cancellationToken);

        var courseDtos = courses.Select(c => new CourseDto(
            c.Id,
            c.Name,
            c.Code,
            c.Description,
            c.DepartmentId,
            c.Department.Name,
            c.Credits,
            c.Classes.Count,
            c.CreatedDate
        )).ToList();

        return Result<List<CourseDto>>.Success(courseDtos);
    }
}