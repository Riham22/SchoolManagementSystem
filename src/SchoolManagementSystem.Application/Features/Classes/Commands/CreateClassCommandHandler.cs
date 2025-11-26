using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Classes.Commands;

public class CreateClassCommandHandler : IRequestHandler<CreateClassCommand, Result<ClassDto>>
{
    private readonly IClassRepository _classRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ITeacherRepository _teacherRepository;

    public CreateClassCommandHandler(
        IClassRepository classRepository,
        ICourseRepository courseRepository,
        ITeacherRepository teacherRepository)
    {
        _classRepository = classRepository;
        _courseRepository = courseRepository;
        _teacherRepository = teacherRepository;
    }

    public async Task<Result<ClassDto>> Handle(CreateClassCommand request, CancellationToken cancellationToken)
    {
        // Validate course exists
        var course = await _courseRepository.GetByIdAsync(request.CourseId, cancellationToken);
        if (course == null)
        {
            return Result<ClassDto>.Failure("Course not found.");
        }

        // Validate teacher exists
        var teacher = await _teacherRepository.GetByIdAsync(request.TeacherId, cancellationToken);
        if (teacher == null)
        {
            return Result<ClassDto>.Failure("Teacher not found.");
        }

        // Validate date range
        if (request.StartDate >= request.EndDate)
        {
            return Result<ClassDto>.Failure("Start date must be before end date.");
        }

        // Validate semester
        var validSemesters = new[] { "Fall", "Spring", "Summer", "Winter" };
        if (!validSemesters.Contains(request.Semester, StringComparer.OrdinalIgnoreCase))
        {
            return Result<ClassDto>.Failure("Invalid semester. Must be one of: Fall, Spring, Summer, Winter");
        }

        var classEntity = new Class
        {
            Name = request.Name,
            CourseId = request.CourseId,
            TeacherId = request.TeacherId,
            Semester = request.Semester,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = true
        };

        await _classRepository.AddAsync(classEntity, cancellationToken);

        var classDto = new ClassDto(
            classEntity.Id,
            classEntity.Name,
            classEntity.CourseId,
            course.Name,
            classEntity.TeacherId,
            teacher.User.Name,
            classEntity.Semester,
            classEntity.StartDate,
            classEntity.EndDate,
            classEntity.IsActive,
            0, 
            classEntity.CreatedDate
        );

        return Result<ClassDto>.Success(classDto);
    }
}