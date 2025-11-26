using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Departments.Queries;

public record GetDepartmentByIdQuery : IRequest<Result<DepartmentDto>>
{
    public int DepartmentId { get; init; }
}

public class GetDepartmentByIdQueryHandler : IRequestHandler<GetDepartmentByIdQuery, Result<DepartmentDto>>
{
    private readonly IDepartmentRepository _departmentRepository;

    public GetDepartmentByIdQueryHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<Result<DepartmentDto>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetWithDetailsAsync(request.DepartmentId, cancellationToken);

        if (department == null)
            return Result<DepartmentDto>.Failure("Department not found" );

        var departmentDto = new DepartmentDto(
            department.Id,
            department.Name,
            department.Description,
            department.HeadOfDepartmentId,
            department.HeadOfDepartment?.User?.Name ?? "Not Assigned",
            department.Courses.Count,
            department.Teachers.Count,
            department.CreatedDate
        );

        return Result<DepartmentDto>.Success(departmentDto);
    }
}