using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Attendance.Queries;

public record GetClassAttendanceQuery : IRequest<Result<List<AttendanceDto>>>
{
    public int ClassId { get; init; }
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
}

public class GetClassAttendanceQueryHandler : IRequestHandler<GetClassAttendanceQuery, Result<List<AttendanceDto>>>
{
    private readonly IAttendanceRepository _attendanceRepository;

    public GetClassAttendanceQueryHandler(IAttendanceRepository attendanceRepository)
    {
        _attendanceRepository = attendanceRepository;
    }

    public async Task<Result<List<AttendanceDto>>> Handle(GetClassAttendanceQuery request, CancellationToken cancellationToken)
    {
        var startDate = request.StartDate ?? DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-30));
        var endDate = request.EndDate ?? DateOnly.FromDateTime(DateTime.UtcNow);

        var attendances = await _attendanceRepository.GetClassAttendanceAsync(
            request.ClassId, startDate, endDate, cancellationToken);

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