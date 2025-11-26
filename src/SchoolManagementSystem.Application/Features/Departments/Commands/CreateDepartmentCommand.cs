using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Departments.Commands;

public record CreateDepartmentCommand : IRequest<Result<DepartmentDto>>
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int? HeadOfDepartmentId { get; init; }
}