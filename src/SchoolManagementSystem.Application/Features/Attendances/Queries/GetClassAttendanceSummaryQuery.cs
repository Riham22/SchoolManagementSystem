using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Attendance.Queries;

public record GetClassAttendanceSummaryQuery : IRequest<Result<ClassAttendanceSummaryDto>>
{
    public int ClassId { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
}

public class GetClassAttendanceSummaryQueryHandler : IRequestHandler<GetClassAttendanceSummaryQuery, Result<ClassAttendanceSummaryDto>>
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IClassRepository _classRepository;

    public GetClassAttendanceSummaryQueryHandler(
        IAttendanceRepository attendanceRepository,
        IClassRepository classRepository)
    {
        _attendanceRepository = attendanceRepository;
        _classRepository = classRepository;
    }

    public async Task<Result<ClassAttendanceSummaryDto>> Handle(GetClassAttendanceSummaryQuery request, CancellationToken cancellationToken)
    {
        var classEntity = await _classRepository.GetByIdAsync(request.ClassId, cancellationToken);
        if (classEntity == null)
            return Result<ClassAttendanceSummaryDto>.Failure("Class not found" );

        var summary = await _attendanceRepository.GetAttendanceSummaryAsync(
            request.ClassId, request.StartDate, request.EndDate, cancellationToken);

        var studentSummaries = summary.Select(s => new StudentAttendanceSummaryDto(
            s.Key,
            s.Value.Present,
            s.Value.Absent,
            s.Value.Late,
            s.Value.AttendancePercentage
        )).ToList();

        var overallSummary = new ClassAttendanceSummaryDto(
            request.ClassId,
            classEntity.Name,
            request.StartDate,
            request.EndDate,
            studentSummaries,
            studentSummaries.Sum(s => s.Present),
            studentSummaries.Sum(s => s.Absent),
            studentSummaries.Sum(s => s.Late),
            studentSummaries.Any() ? studentSummaries.Average(s => s.AttendancePercentage) : 0
        );

        return Result<ClassAttendanceSummaryDto>.Success(overallSummary);
    }
}