using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Departments.Commands;

public record DeleteDepartmentCommand : IRequest<Result>
{
    public int DepartmentId { get; init; }
}