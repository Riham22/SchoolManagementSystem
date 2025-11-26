using MediatR;
using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Features.Classes.Commands;

public record AssignStudentToClassCommand : IRequest<Result>
{
    public int StudentId { get; init; }
    public int ClassId { get; init; }
}