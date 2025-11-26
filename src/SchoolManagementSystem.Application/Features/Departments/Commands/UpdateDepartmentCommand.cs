using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Departments.Commands;

public record UpdateDepartmentCommand : IRequest<Result<DepartmentDto>>
{
    public int DepartmentId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int? HeadOfDepartmentId { get; init; }
}