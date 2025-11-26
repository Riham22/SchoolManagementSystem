using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Courses.Commands;

public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, Result<CourseDto>>
{
    private readonly ICourseRepository _courseRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public CreateCourseCommandHandler(
        ICourseRepository courseRepository,
        IDepartmentRepository departmentRepository)
    {
        _courseRepository = courseRepository;
        _departmentRepository = departmentRepository;
    }

    public async Task<Result<CourseDto>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {

        var department = await _departmentRepository.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department == null)
        {
            return Result<CourseDto>.Failure("Department not found.");
        }


        if (!await _courseRepository.IsCourseCodeUniqueAsync(request.Code, request.DepartmentId, cancellationToken))
        {
            return Result<CourseDto>.Failure("Course code must be unique within the department.");
        }


        if (request.Credits < 1 || request.Credits > 6)
        {
            return Result<CourseDto>.Failure("Credits must be between 1 and 6.");
        }

        var course = new Course
        {
            Name = request.Name,
            Code = request.Code,
            Description = request.Description,
            DepartmentId = request.DepartmentId,
            Credits = request.Credits
        };

        await _courseRepository.AddAsync(course, cancellationToken);

        var courseDto = new CourseDto(
            course.Id,
            course.Name,
            course.Code,
            course.Description,
            course.DepartmentId,
            department.Name,
            course.Credits,
            0, 
            course.CreatedDate
        );

        return Result<CourseDto>.Success(courseDto);
    }
}