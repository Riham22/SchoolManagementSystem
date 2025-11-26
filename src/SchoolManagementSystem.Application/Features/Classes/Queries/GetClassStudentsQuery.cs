using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Classes.Queries;

public record GetClassStudentsQuery : IRequest<Result<List<StudentDto>>>
{
    public int ClassId { get; init; }
}

public class GetClassStudentsQueryHandler : IRequestHandler<GetClassStudentsQuery, Result<List<StudentDto>>>
{
    private readonly IStudentRepository _studentRepository;

    public GetClassStudentsQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<Result<List<StudentDto>>> Handle(GetClassStudentsQuery request, CancellationToken cancellationToken)
    {
        var students = await _studentRepository.GetStudentsInClassAsync(request.ClassId, cancellationToken);

        var studentDtos = students.Select(s => new StudentDto(
            s.Id,
            s.UserId,
            s.User.Name,
            s.User.Email,
            s.StudentId,
            s.EnrollmentDate,
            s.StudentClasses.Count,
            s.CreatedDate
        )).ToList();

        return Result<List<StudentDto>>.Success(studentDtos);
    }
}