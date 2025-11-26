using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Features.Departments.Commands;
using SchoolManagementSystem.Application.Features.Departments.Queries;
using SchoolManagementSystem.Application.Features.Users.Queries;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Shared.Utilities;

namespace SchoolManagementSystem.API.Controllers;

[Authorize(Policy = Constants.Policies.RequireAdmin)]
[ApiController]
[Route("api/admin/[controller]")]
public class AdminController : BaseApiController
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #region Users Management

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var query = new GetAllUsersQuery { PageNumber = pageNumber, PageSize = pageSize };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [HttpGet("users/{id}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var query = new GetUserByIdQuery { UserId = id };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    #endregion

    #region Departments Management

    [HttpGet("departments")]
    public async Task<IActionResult> GetDepartments()
    {
        var query = new GetAllDepartmentsQuery();
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [HttpGet("departments/{id}")]
    public async Task<IActionResult> GetDepartmentById(int id)
    {
        var query = new GetDepartmentByIdQuery { DepartmentId = id };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [HttpPost("departments")]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentRequest request)
    {
        var command = new CreateDepartmentCommand
        {
            Name = request.Name,
            Description = request.Description,
            HeadOfDepartmentId = request.HeadOfDepartmentId
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPut("departments/{id}")]
    public async Task<IActionResult> UpdateDepartment(int id, [FromBody] UpdateDepartmentRequest request)
    {
        var command = new UpdateDepartmentCommand
        {
            DepartmentId = id,
            Name = request.Name,
            Description = request.Description,
            HeadOfDepartmentId = request.HeadOfDepartmentId
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpDelete("departments/{id}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var command = new DeleteDepartmentCommand { DepartmentId = id };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    #endregion
}