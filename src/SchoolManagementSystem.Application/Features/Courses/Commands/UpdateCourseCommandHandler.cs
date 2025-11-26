using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Courses.Commands;

public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, Result<CourseDto>>
{
    private readonly ICourseRepository _courseRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public UpdateCourseCommandHandler(
        ICourseRepository courseRepository,
        IDepartmentRepository departmentRepository)
    {
        _courseRepository = courseRepository;
        _departmentRepository = departmentRepository;
    }

    public async Task<Result<CourseDto>> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetByIdAsync(request.CourseId, cancellationToken);
        if (course == null)
        {
            return Result<CourseDto>.Failure("Course not found.");
        }

        // Validate department exists
        var department = await _departmentRepository.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department == null)
        {
            return Result<CourseDto>.Failure("Department not found.");
        }

        // Validate course code uniqueness within department (excluding current course)
        if (course.Code != request.Code &&
            !await _courseRepository.IsCourseCodeUniqueAsync(request.Code, request.DepartmentId, cancellationToken))
        {
            return Result<CourseDto>.Failure("Course code must be unique within the department.");
        }


        if (request.Credits < 1 || request.Credits > 6)
        {
            return Result<CourseDto>.Failure("Credits must be between 1 and 6.");
        }

        course.Name = request.Name;
        course.Code = request.Code;
        course.Description = request.Description;
        course.DepartmentId = request.DepartmentId;
        course.Credits = request.Credits;
        course.UpdatedDate = DateTime.UtcNow;

        await _courseRepository.UpdateAsync(course, cancellationToken);

        var updatedCourse = await _courseRepository.GetWithDetailsAsync(course.Id, cancellationToken);

        var courseDto = new CourseDto(
            updatedCourse!.Id,
            updatedCourse.Name,
            updatedCourse.Code,
            updatedCourse.Description,
            updatedCourse.DepartmentId,
            updatedCourse.Department.Name,
            updatedCourse.Credits,
            updatedCourse.Classes.Count,
            updatedCourse.CreatedDate
        );

        return Result<CourseDto>.Success(courseDto);
    }
}