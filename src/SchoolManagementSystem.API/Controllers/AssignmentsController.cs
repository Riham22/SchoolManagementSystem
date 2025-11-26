using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Features.Assignments.Queries;
using SchoolManagementSystem.Shared.Utilities;

namespace SchoolManagementSystem.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AssignmentsController : BaseApiController
{
    private readonly IMediator _mediator;

    public AssignmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAssignmentById(int id)
    {
        var query = new GetAssignmentByIdQuery { AssignmentId = id };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [Authorize(Policy = Constants.Policies.RequireAdminOrTeacher)]
    [HttpGet("{id}/submissions")]
    public async Task<IActionResult> GetAssignmentSubmissions(int id)
    {
        var query = new GetAssignmentByIdQuery { AssignmentId = id };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }
}

//    [Authorize(Policy = Constants.Policies.RequireAdminOrTeacher)]
//    [HttpGet("{id}/submissions/ungraded")]
//    public async Task<IActionResult> GetUngradedSubmissions(int id)
//    {
//        var query = new GetUngradedSubmissionsQuery { AssignmentId = id };
//        var result = await _mediator.Send(query);
//        return HandleResult(result);
//    }
//}