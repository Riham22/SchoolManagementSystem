using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Classes.Queries;

public record GetStudentClassesQuery : IRequest<Result<List<ClassDto>>>
{
    public int StudentId { get; init; }
}

public class GetStudentClassesQueryHandler : IRequestHandler<GetStudentClassesQuery, Result<List<ClassDto>>>
{
    private readonly IClassRepository _classRepository;

    public GetStudentClassesQueryHandler(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    public async Task<Result<List<ClassDto>>> Handle(GetStudentClassesQuery request, CancellationToken cancellationToken)
    {
        var classes = await _classRepository.GetByStudentIdAsync(request.StudentId, cancellationToken);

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