using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Assignments.Commands;

public class GradeSubmissionCommandHandler : IRequestHandler<GradeSubmissionCommand, Result<SubmissionDto>>
{
    private readonly ISubmissionRepository _submissionRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly IAssignmentRepository _assignmentRepository;

    public GradeSubmissionCommandHandler(
        ISubmissionRepository submissionRepository,
        ITeacherRepository teacherRepository,
        IAssignmentRepository assignmentRepository)
    {
        _submissionRepository = submissionRepository;
        _teacherRepository = teacherRepository;
        _assignmentRepository = assignmentRepository;
    }

    public async Task<Result<SubmissionDto>> Handle(GradeSubmissionCommand request, CancellationToken cancellationToken)
    {

        var submission = await _submissionRepository.GetWithDetailsAsync(request.SubmissionId, cancellationToken);
        if (submission == null)
        {
            return Result<SubmissionDto>.Failure("Submission not found.");
        }


        var teacher = await _teacherRepository.GetByIdAsync(request.GradedByTeacherId, cancellationToken);
        if (teacher == null)
        {
            return Result<SubmissionDto>.Failure("Teacher not found.");
        }

        var assignment = await _assignmentRepository.GetByIdAsync(submission.AssignmentId, cancellationToken);
        if (assignment!.CreatedByTeacherId != request.GradedByTeacherId)
        {
            return Result<SubmissionDto>.Failure("Only the teacher who created the assignment can grade submissions.");
        }


        if (request.Grade < 0 || request.Grade > 100)
        {
            return Result<SubmissionDto>.Failure("Grade must be between 0 and 100.");
        }

        submission.Grade = request.Grade;
        submission.Remarks = request.Remarks;
        submission.GradedByTeacherId = request.GradedByTeacherId;
        submission.UpdatedDate = DateTime.UtcNow;

        await _submissionRepository.UpdateAsync(submission, cancellationToken);

        var submissionDto = new SubmissionDto(
            submission.Id,
            submission.AssignmentId,
            assignment.Title,
            submission.StudentId,
            submission.Student.User.Name,
            submission.SubmittedDate,
            submission.FileUrl,
            submission.Grade,
            submission.Remarks,
            submission.GradedByTeacherId,
            teacher.User.Name,
            submission.CreatedDate
        );

        return Result<SubmissionDto>.Success(submissionDto);
    }
}