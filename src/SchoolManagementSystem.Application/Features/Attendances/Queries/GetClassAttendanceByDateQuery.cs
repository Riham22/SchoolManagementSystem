using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Attendance.Queries;

public record GetClassAttendanceByDateQuery : IRequest<Result<List<AttendanceDto>>>
{
    public int ClassId { get; init; }
    public DateOnly Date { get; init; }
}

public class GetClassAttendanceByDateQueryHandler : IRequestHandler<GetClassAttendanceByDateQuery, Result<List<AttendanceDto>>>
{
    private readonly IAttendanceRepository _attendanceRepository;

    public GetClassAttendanceByDateQueryHandler(IAttendanceRepository attendanceRepository)
    {
        _attendanceRepository = attendanceRepository;
    }

    public async Task<Result<List<AttendanceDto>>> Handle(GetClassAttendanceByDateQuery request, CancellationToken cancellationToken)
    {
        var attendances = await _attendanceRepository.GetByClassAndDateAsync(
            request.ClassId, request.Date, cancellationToken);

        var attendanceDtos = attendances.Select(a => new AttendanceDto(
            a.Id,
            a.ClassId,
            a.Class.Name,
            a.StudentId,
            a.Student.User.Name,
            a.Date,
            a.Status,
            a.MarkedByTeacherId,
            a.MarkedByTeacher.User.Name,
            a.CreatedDate
        )).ToList();

        return Result<List<AttendanceDto>>.Success(attendanceDtos);
    }
}