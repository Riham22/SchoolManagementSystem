using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Features.Classes.Queries;
using SchoolManagementSystem.Application.Features.Attendance.Queries;
using SchoolManagementSystem.Application.Features.Assignments.Commands;
using SchoolManagementSystem.Application.Features.Assignments.Queries;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Shared.Utilities;

namespace SchoolManagementSystem.API.Controllers;

[Authorize(Policy = Constants.Policies.RequireStudent)]
[ApiController]
[Route("api/student/[controller]")]
public class StudentController : BaseApiController
{
    private readonly IMediator _mediator;

    public StudentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #region Classes

    [HttpGet("classes")]
    public async Task<IActionResult> GetMyClasses()
    {
        var studentId = GetCurrentUserId();
        var query = new GetStudentClassesQuery { StudentId = studentId };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    #endregion

    #region Attendance

    [HttpGet("attendance")]
    public async Task<IActionResult> GetMyAttendance([FromQuery] int? classId, [FromQuery] DateOnly? startDate, [FromQuery] DateOnly? endDate)
    {
        var studentId = GetCurrentUserId();
        var query = new GetStudentAttendanceQuery
        {
            StudentId = studentId,
            ClassId = classId,
            StartDate = startDate,
            EndDate = endDate
        };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    #endregion

    #region Assignments

    [HttpGet("assignments")]
    public async Task<IActionResult> GetMyAssignments([FromQuery] int? classId)
    {
        var studentId = GetCurrentUserId();
        var query = new GetStudentAssignmentsQuery
        {
            StudentId = studentId,
            ClassId = classId
        };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [HttpGet("assignments/{assignmentId}")]
    public async Task<IActionResult> GetAssignmentById(int assignmentId)
    {
        var query = new GetAssignmentByIdQuery { AssignmentId = assignmentId };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [HttpPost("assignments/{assignmentId}/submit")]
    public async Task<IActionResult> SubmitAssignment(int assignmentId, [FromBody] SubmitAssignmentRequest request)
    {
        var studentId = GetCurrentUserId();
        var command = new SubmitAssignmentCommand
        {
            AssignmentId = assignmentId,
            StudentId = studentId,
            FileUrl = request.FileUrl,
            SubmittedDate = DateTime.UtcNow
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpGet("submissions")]
    public async Task<IActionResult> GetMySubmissions([FromQuery] int assignmentId)
    {
        var studentId = GetCurrentUserId();
        var query = new GetAssignmentByIdQuery
        {
            //StudentId = studentId,
            AssignmentId = assignmentId
        };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    #endregion

    #region Grades

    [HttpGet("grades")]
    public async Task<IActionResult> GetMyGrades([FromQuery] int? classId)
    {
        var studentId = GetCurrentUserId();
        var query = new GetStudentGradesQuery
        {
            StudentId = studentId,
            ClassId = classId
        };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    #endregion
}