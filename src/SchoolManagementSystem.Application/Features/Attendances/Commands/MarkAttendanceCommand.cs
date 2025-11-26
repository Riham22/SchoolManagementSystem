using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.Features.Attendances.Commands;

public record MarkAttendanceCommand : IRequest<Result<AttendanceDto>>
{
    public int ClassId { get; init; }
    public int StudentId { get; init; }
    public DateOnly Date { get; init; }
    public AttendanceStatus Status { get; init; }
    public int MarkedByTeacherId { get; init; }
}