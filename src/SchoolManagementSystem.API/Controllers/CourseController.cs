using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Application.Features.Courses.Commands;
using SchoolManagementSystem.Application.Features.Courses.Queries;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Shared.Utilities;

namespace SchoolManagementSystem.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CoursesController : BaseApiController
{
    private readonly IMediator _mediator;

    public CoursesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetCourses()
    {
        var query = new GetAllCoursesQuery();
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCourseById(int id)
    {
        var query = new GetCourseByIdQuery { CourseId = id };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [HttpGet("department/{departmentId}")]
    public async Task<IActionResult> GetCoursesByDepartment(int departmentId)
    {
        var query = new GetCoursesByDepartmentQuery { DepartmentId = departmentId };
        var result = await _mediator.Send(query);
        return HandleResult(result);
    }

    [Authorize(Policy = Constants.Policies.RequireAdmin)]
    [HttpPost]
    public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
    {
        var command = new CreateCourseCommand
        {
            Name = request.Name,
            Code = request.Code,
            Description = request.Description,
            DepartmentId = request.DepartmentId,
            Credits = request.Credits
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [Authorize(Policy = Constants.Policies.RequireAdmin)]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseRequest request)
    {
        var command = new UpdateCourseCommand
        {
            CourseId = id,
            Name = request.Name,
            Code = request.Code,
            Description = request.Description,
            DepartmentId = request.DepartmentId,
            Credits = request.Credits
        };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [Authorize(Policy = Constants.Policies.RequireAdmin)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var command = new DeleteCourseCommand { CourseId = id };
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }
}