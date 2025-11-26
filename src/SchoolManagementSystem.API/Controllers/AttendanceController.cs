using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Features.Attendance.Queries;
using SchoolManagementSystem.Shared.Utilities;

namespace SchoolManagementSystem.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AttendanceController : BaseApiController
{
    private readonly IMediator _mediator;

    public AttendanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Policy = Constants.Policies.RequireAdminOrTeacher)]
    [HttpGet("class/{classId}")]
    public async Task<IActionResult> GetClassAttendance(int classId, [FromQuery] DateOnly date)
    {
        var query = new GetClassAttendanceByDateQuery
        {
            ClassId = classId,
            Date = date
        };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [Authorize(Policy = Constants.Policies.RequireAdminOrTeacher)]
    [HttpGet("class/{classId}/report")]
    public async Task<IActionResult> GetClassAttendanceReport(int classId, [FromQuery] DateOnly startDate, [FromQuery] DateOnly endDate)
    {
        var query = new GetClassAttendanceSummaryQuery
        {
            ClassId = classId,
            StartDate = startDate,
            EndDate = endDate
        };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }
}