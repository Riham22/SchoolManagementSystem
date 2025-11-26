using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Classes.Commands;

public class AssignStudentToClassCommandHandler : IRequestHandler<AssignStudentToClassCommand, Result>
{
    private readonly IStudentClassRepository _studentClassRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IClassRepository _classRepository;

    public AssignStudentToClassCommandHandler(
        IStudentClassRepository studentClassRepository,
        IStudentRepository studentRepository,
        IClassRepository classRepository)
    {
        _studentClassRepository = studentClassRepository;
        _studentRepository = studentRepository;
        _classRepository = classRepository;
    }

    public async Task<Result> Handle(AssignStudentToClassCommand request, CancellationToken cancellationToken)
    {

        var student = await _studentRepository.GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null)
        {
            return Result.Failure("Student not found.");
        }


        var classEntity = await _classRepository.GetByIdAsync(request.ClassId, cancellationToken);
        if (classEntity == null)
        {
            return Result.Failure("Class not found.");
        }

        if (!classEntity.IsActive)
        {
            return Result.Failure("Cannot assign student to inactive class.");
        }


        var existingEnrollment = await _studentClassRepository.GetByStudentAndClassAsync(
            request.StudentId, request.ClassId, cancellationToken);

        if (existingEnrollment != null)
        {
            return Result.Failure("Student is already enrolled in this class.");
        }

        var studentClass = new StudentClass
        {
            StudentId = request.StudentId,
            ClassId = request.ClassId,
            EnrollmentDate = DateTime.UtcNow
        };

        await _studentClassRepository.AddAsync(studentClass, cancellationToken);
        return Result.Success();
    }
}