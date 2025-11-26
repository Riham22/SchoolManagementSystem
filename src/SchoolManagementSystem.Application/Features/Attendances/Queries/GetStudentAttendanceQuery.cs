using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Attendance.Queries;

public record GetStudentAttendanceQuery : IRequest<Result<List<AttendanceDto>>>
{
    public int StudentId { get; init; }
    public int? ClassId { get; init; }
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
}

public class GetStudentAttendanceQueryHandler : IRequestHandler<GetStudentAttendanceQuery, Result<List<AttendanceDto>>>
{
    private readonly IAttendanceRepository _attendanceRepository;

    public GetStudentAttendanceQueryHandler(IAttendanceRepository attendanceRepository)
    {
        _attendanceRepository = attendanceRepository;
    }

    public async Task<Result<List<AttendanceDto>>> Handle(GetStudentAttendanceQuery request, CancellationToken cancellationToken)
    {
        if (!request.ClassId.HasValue)
            return Result<List<AttendanceDto>>.Failure("Class ID is required" );

        var attendances = await _attendanceRepository.GetStudentAttendanceAsync(
            request.StudentId, request.ClassId.Value, cancellationToken);


        if (request.StartDate.HasValue)
            attendances = attendances.Where(a => a.Date >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            attendances = attendances.Where(a => a.Date <= request.EndDate.Value);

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