using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Classes.Queries;

public record GetAllClassesQuery : IRequest<Result<List<ClassDto>>>
{
    public int? CourseId { get; init; }
    public int? TeacherId { get; init; }
    public bool? ActiveOnly { get; init; } = true;
}

public class GetAllClassesQueryHandler : IRequestHandler<GetAllClassesQuery, Result<List<ClassDto>>>
{
    private readonly IClassRepository _classRepository;

    public GetAllClassesQueryHandler(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    public async Task<Result<List<ClassDto>>> Handle(GetAllClassesQuery request, CancellationToken cancellationToken)
    {
        var classes = await _classRepository.GetAllAsync(cancellationToken);

        // Apply filters
        if (request.CourseId.HasValue)
            classes = classes.Where(c => c.CourseId == request.CourseId.Value);

        if (request.TeacherId.HasValue)
            classes = classes.Where(c => c.TeacherId == request.TeacherId.Value);

        if (request.ActiveOnly == true)
            classes = classes.Where(c => c.IsActive && c.EndDate >= DateOnly.FromDateTime(DateTime.UtcNow));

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