using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Assignments.Commands;

public class CreateAssignmentCommandHandler : IRequestHandler<CreateAssignmentCommand, Result<AssignmentDto>>
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IClassRepository _classRepository;
    private readonly ITeacherRepository _teacherRepository;

    public CreateAssignmentCommandHandler(
        IAssignmentRepository assignmentRepository,
        IClassRepository classRepository,
        ITeacherRepository teacherRepository)
    {
        _assignmentRepository = assignmentRepository;
        _classRepository = classRepository;
        _teacherRepository = teacherRepository;
    }

    public async Task<Result<AssignmentDto>> Handle(CreateAssignmentCommand request, CancellationToken cancellationToken)
    {

        var classEntity = await _classRepository.GetByIdAsync(request.ClassId, cancellationToken);
        if (classEntity == null)
        {
            return Result<AssignmentDto>.Failure("Class not found.");
        }


        var teacher = await _teacherRepository.GetByIdAsync(request.CreatedByTeacherId, cancellationToken);
        if (teacher == null)
        {
            return Result<AssignmentDto>.Failure("Teacher not found.");
        }

        if (classEntity.TeacherId != request.CreatedByTeacherId)
        {
            return Result<AssignmentDto>.Failure("Teacher is not assigned to this class.");
        }


        if (request.DueDate <= DateTime.UtcNow)
        {
            return Result<AssignmentDto>.Failure("Due date must be in the future.");
        }

        var assignment = new Assignment
        {
            ClassId = request.ClassId,
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            CreatedByTeacherId = request.CreatedByTeacherId
        };

        await _assignmentRepository.AddAsync(assignment, cancellationToken);

        var assignmentDto = new AssignmentDto(
            assignment.Id,
            assignment.ClassId,
            classEntity.Name,
            assignment.Title,
            assignment.Description,
            assignment.DueDate,
            assignment.CreatedByTeacherId,
            teacher.User.Name,
            0, 
            assignment.CreatedDate
        );

        return Result<AssignmentDto>.Success(assignmentDto);
    }
}