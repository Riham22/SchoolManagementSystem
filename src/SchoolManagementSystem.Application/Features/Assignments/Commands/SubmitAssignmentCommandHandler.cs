using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Assignments.Commands;

public class SubmitAssignmentCommandHandler : IRequestHandler<SubmitAssignmentCommand, Result<SubmissionDto>>
{
    private readonly ISubmissionRepository _submissionRepository;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IClassRepository _classRepository;

    public SubmitAssignmentCommandHandler(
        ISubmissionRepository submissionRepository,
        IAssignmentRepository assignmentRepository,
        IStudentRepository studentRepository,
        IClassRepository classRepository)
    {
        _submissionRepository = submissionRepository;
        _assignmentRepository = assignmentRepository;
        _studentRepository = studentRepository;
        _classRepository = classRepository;
    }

    public async Task<Result<SubmissionDto>> Handle(SubmitAssignmentCommand request, CancellationToken cancellationToken)
    {

        var assignment = await _assignmentRepository.GetByIdAsync(request.AssignmentId, cancellationToken);
        if (assignment == null)
        {
            return Result<SubmissionDto>.Failure("Assignment not found.");
        }

        if (request.SubmittedDate > assignment.DueDate)
        {
            return Result<SubmissionDto>.Failure("Cannot submit assignment after due date.");
        }


        var student = await _studentRepository.GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null)
        {
            return Result<SubmissionDto>.Failure("Student not found.");
        }

        var isEnrolled = await _classRepository.IsStudentEnrolledAsync(request.StudentId, assignment.ClassId, cancellationToken);
        if (!isEnrolled)
        {
            return Result<SubmissionDto>.Failure("Student is not enrolled in this class.");
        }


        var existingSubmission = await _submissionRepository.GetByStudentAndAssignmentAsync(
            request.StudentId, request.AssignmentId, cancellationToken);

        if (existingSubmission != null)
        {
            return Result<SubmissionDto>.Failure("Assignment has already been submitted.");
        }

        var submission = new Submission
        {
            AssignmentId = request.AssignmentId,
            StudentId = request.StudentId,
            SubmittedDate = request.SubmittedDate,
            FileUrl = request.FileUrl
        };

        await _submissionRepository.AddAsync(submission, cancellationToken);

        var submissionDto = new SubmissionDto(
            submission.Id,
            submission.AssignmentId,
            assignment.Title,
            submission.StudentId,
            student.User.Name,
            submission.SubmittedDate,
            submission.FileUrl,
            submission.Grade,
            submission.Remarks,
            submission.GradedByTeacherId,
            null, 
            submission.CreatedDate
        );

        return Result<SubmissionDto>.Success(submissionDto);
    }
}