using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Classes.Commands;

public class UpdateClassCommandHandler : IRequestHandler<UpdateClassCommand, Result<ClassDto>>
{
    private readonly IClassRepository _classRepository;

    public UpdateClassCommandHandler(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    public async Task<Result<ClassDto>> Handle(UpdateClassCommand request, CancellationToken cancellationToken)
    {
        var classEntity = await _classRepository.GetWithDetailsAsync(request.ClassId, cancellationToken);
        if (classEntity == null)
        {
            return Result<ClassDto>.Failure("Class not found.");
        }


        if (request.StartDate >= request.EndDate)
        {
            return Result<ClassDto>.Failure("Start date must be before end date.");
        }


        var validSemesters = new[] { "Fall", "Spring", "Summer", "Winter" };
        if (!validSemesters.Contains(request.Semester, StringComparer.OrdinalIgnoreCase))
        {
            return Result<ClassDto>.Failure("Invalid semester. Must be one of: Fall, Spring, Summer, Winter");
        }

        classEntity.Name = request.Name;
        classEntity.Semester = request.Semester;
        classEntity.StartDate = request.StartDate;
        classEntity.EndDate = request.EndDate;
        classEntity.IsActive = request.IsActive;
        classEntity.UpdatedDate = DateTime.UtcNow;

        await _classRepository.UpdateAsync(classEntity, cancellationToken);

        var classDto = new ClassDto(
            classEntity.Id,
            classEntity.Name,
            classEntity.CourseId,
            classEntity.Course.Name,
            classEntity.TeacherId,
            classEntity.Teacher.User.Name,
            classEntity.Semester,
            classEntity.StartDate,
            classEntity.EndDate,
            classEntity.IsActive,
            classEntity.StudentClasses.Count,
            classEntity.CreatedDate
        );

        return Result<ClassDto>.Success(classDto);
    }
}