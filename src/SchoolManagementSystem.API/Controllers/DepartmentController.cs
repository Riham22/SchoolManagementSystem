using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Features.Departments.Queries;
using SchoolManagementSystem.Shared.Utilities;

namespace SchoolManagementSystem.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : BaseApiController
{
    private readonly IMediator _mediator;

    public DepartmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetDepartments()
    {
        var query = new GetAllDepartmentsQuery();
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetDepartmentById(int id)
    {
        var query = new GetDepartmentByIdQuery { DepartmentId = id };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [HttpGet("{id}/courses")]
    public async Task<IActionResult> GetDepartmentCourses(int id)
    {
        var query = new GetDepartmentCoursesQuery { DepartmentId = id };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [Authorize(Policy = Constants.Policies.RequireAdmin)]
    [HttpGet("{id}/teachers")]
    public async Task<IActionResult> GetDepartmentTeachers(int id)
    {
        var query = new GetDepartmentTeachersQuery { DepartmentId = id };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }
}