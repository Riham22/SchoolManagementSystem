using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Classes.Queries;

public record GetTeacherClassesQuery : IRequest<Result<List<ClassDto>>>
{
    public int TeacherId { get; init; }
}

public class GetTeacherClassesQueryHandler : IRequestHandler<GetTeacherClassesQuery, Result<List<ClassDto>>>
{
    private readonly IClassRepository _classRepository;

    public GetTeacherClassesQueryHandler(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    public async Task<Result<List<ClassDto>>> Handle(GetTeacherClassesQuery request, CancellationToken cancellationToken)
    {
        var classes = await _classRepository.GetByTeacherIdAsync(request.TeacherId, cancellationToken);

        var classDtos = classes.Select(c => new ClassDto(
            c.Id,
            c.Name,
            c.CourseId,
            c.Course.Name,
            c.TeacherId,
            c.Teacher.User.Name,
            c.Semester,
            c.StartDate,
            c.EndDate,
            c.IsActive,
            c.StudentClasses.Count,
            c.CreatedDate
        )).ToList();

        return Result<List<ClassDto>>.Success(classDtos);
    }
}