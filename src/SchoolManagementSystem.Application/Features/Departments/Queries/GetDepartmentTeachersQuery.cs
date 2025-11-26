using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Departments.Queries;

public record GetDepartmentTeachersQuery : IRequest<Result<List<TeacherDto>>>
{
    public int DepartmentId { get; init; }
}

public class GetDepartmentTeachersQueryHandler : IRequestHandler<GetDepartmentTeachersQuery, Result<List<TeacherDto>>>
{
    private readonly ITeacherRepository _teacherRepository;

    public GetDepartmentTeachersQueryHandler(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }

    public async Task<Result<List<TeacherDto>>> Handle(GetDepartmentTeachersQuery request, CancellationToken cancellationToken)
    {
        var teachers = await _teacherRepository.GetTeachersByDepartmentAsync(request.DepartmentId, cancellationToken);

        var teacherDtos = teachers.Select(t => new TeacherDto(
            t.Id,
            t.UserId,
            t.User.Name,
            t.User.Email,
            t.EmployeeId,
            t.DepartmentId,
            t.Department?.Name ?? "No Department",
            t.Classes.Count,
            t.CreatedAssignments.Count,
            t.CreatedDate
        )).ToList();

        return Result<List<TeacherDto>>.Success(teacherDtos);
    }
}