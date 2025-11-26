using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Features.Attendance.Commands;
using SchoolManagementSystem.Application.Features.Attendance.Queries;
using SchoolManagementSystem.Application.Features.Classes.Commands;
using SchoolManagementSystem.Application.Features.Classes.Queries;
using SchoolManagementSystem.Application.Features.Assignments.Commands;
using SchoolManagementSystem.Application.Features.Assignments.Queries;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Shared.Utilities;
using SchoolManagementSystem.Application.Features.Attendances.Commands;

namespace SchoolManagementSystem.API.Controllers;

[Authorize(Policy = Constants.Policies.RequireTeacher)]
[ApiController]
[Route("api/teacher/[controller]")]
public class TeacherController : BaseApiController
{
    private readonly IMediator _mediator;

    public TeacherController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #region Classes Management

    [HttpGet("classes")]
    public async Task<IActionResult> GetMyClasses()
    {
        var teacherId = GetCurrentUserId();
        var query = new GetTeacherClassesQuery { TeacherId = teacherId };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [HttpPost("classes")]
    public async Task<IActionResult> CreateClass([FromBody] CreateClassRequest request)
    {
        var command = new CreateClassCommand
        {
            Name = request.Name,
            CourseId = request.CourseId,
            TeacherId = GetCurrentUserId(),
            Semester = request.Semester,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPut("classes/{id}")]
    public async Task<IActionResult> UpdateClass(int id, [FromBody] UpdateClassRequest request)
    {
        var command = new UpdateClassCommand
        {
            ClassId = id,
            Name = request.Name,
            Semester = request.Semester,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = request.IsActive
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPost("classes/{classId}/students/{studentId}")]
    public async Task<IActionResult> AssignStudentToClass(int classId, int studentId)
    {
        var command = new AssignStudentToClassCommand
        {
            ClassId = classId,
            StudentId = studentId
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    #endregion

    #region Attendance Management

    [HttpPost("attendance")]
    public async Task<IActionResult> MarkAttendance([FromBody] MarkAttendanceRequest request)
    {
        var command = new MarkAttendanceCommand
        {
            ClassId = request.ClassId,
            StudentId = request.StudentId,
            Date = request.Date,
            Status = request.Status,
            MarkedByTeacherId = GetCurrentUserId()
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPost("attendance/bulk")]
    public async Task<IActionResult> MarkBulkAttendance([FromBody] MarkBulkAttendanceRequest request)
    {
        var command = new MarkAttendanceCommand
        {
            ClassId = request.ClassId,
            Date = request.Date,
            //AttendanceRecords = request.AttendanceRecords,
            MarkedByTeacherId = GetCurrentUserId()
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpGet("attendance/{classId}")]
    public async Task<IActionResult> GetClassAttendance(int classId, [FromQuery] DateOnly? startDate, [FromQuery] DateOnly? endDate)
    {
        var query = new GetClassAttendanceQuery
        {
            ClassId = classId,
            StartDate = startDate,
            EndDate = endDate
        };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    #endregion

    #region Assignments Management

    [HttpPost("assignments")]
    public async Task<IActionResult> CreateAssignment([FromBody] CreateAssignmentRequest request)
    {
        var command = new CreateAssignmentCommand
        {
            ClassId = request.ClassId,
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            CreatedByTeacherId = GetCurrentUserId()
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpGet("assignments/{classId}")]
    public async Task<IActionResult> GetClassAssignments(int classId)
    {
        var query = new GetClassAssignmentsQuery { ClassId = classId };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [HttpGet("assignments/{assignmentId}/submissions")]
    public async Task<IActionResult> GetAssignmentSubmissions(int assignmentId)
    {
        var query = new GetAssignmentByIdQuery { AssignmentId = assignmentId };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [HttpPost("submissions/{submissionId}/grade")]
    public async Task<IActionResult> GradeSubmission(int submissionId, [FromBody] GradeSubmissionRequest request)
    {
        var command = new GradeSubmissionCommand
        {
            SubmissionId = submissionId,
            Grade = request.Grade,
            Remarks = request.Remarks,
            GradedByTeacherId = GetCurrentUserId()
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    #endregion
}