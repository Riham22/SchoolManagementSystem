using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Classes.Queries;

public record GetClassByIdQuery : IRequest<Result<ClassDto>>
{
    public int ClassId { get; init; }
}

public class GetClassByIdQueryHandler : IRequestHandler<GetClassByIdQuery, Result<ClassDto>>
{
    private readonly IClassRepository _classRepository;

    public GetClassByIdQueryHandler(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    public async Task<Result<ClassDto>> Handle(GetClassByIdQuery request, CancellationToken cancellationToken)
    {
        var classEntity = await _classRepository.GetWithDetailsAsync(request.ClassId, cancellationToken);

        if (classEntity == null)
            return Result<ClassDto>.Failure("Class not found" );

        var classDto = new ClassDto(
            classEntity.Id,
            classEntity.Name,
            classEntity.CourseId,
            classEntity.Course.Name,
            classEntity.TeacherId,
            classEntity.Teacher.User.Name,
            classEntity.Semester,
            classEntity.StartDate,
            classEntity.EndDate,
            classEntity.IsActive,
            classEntity.StudentClasses.Count,
            classEntity.CreatedDate
        );

        return Result<ClassDto>.Success(classDto);
    }
}