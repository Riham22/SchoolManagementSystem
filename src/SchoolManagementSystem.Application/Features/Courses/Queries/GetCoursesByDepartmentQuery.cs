using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Courses.Queries;

public record GetCoursesByDepartmentQuery : IRequest<Result<List<CourseDto>>>
{
    public int DepartmentId { get; init; }
}

public class GetCoursesByDepartmentQueryHandler : IRequestHandler<GetCoursesByDepartmentQuery, Result<List<CourseDto>>>
{
    private readonly ICourseRepository _courseRepository;

    public GetCoursesByDepartmentQueryHandler(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<Result<List<CourseDto>>> Handle(GetCoursesByDepartmentQuery request, CancellationToken cancellationToken)
    {
        var courses = await _courseRepository.GetByDepartmentIdAsync(request.DepartmentId, cancellationToken);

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