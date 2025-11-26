using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;

namespace SchoolManagementSystem.Application.Features.Departments.Queries;

public record GetAllDepartmentsQuery : IRequest<Result<List<DepartmentDto>>>;

public class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, Result<List<DepartmentDto>>>
{
    private readonly IDepartmentRepository _departmentRepository;

    public GetAllDepartmentsQueryHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<Result<List<DepartmentDto>>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var departments = await _departmentRepository.GetAllWithDetailsAsync(cancellationToken);

        var departmentDtos = departments.Select(d => new DepartmentDto(
            d.Id,
            d.Name,
            d.Description,
            d.HeadOfDepartmentId,
            d.HeadOfDepartment?.User?.Name ?? "Not Assigned",
            d.Courses.Count,
            d.Teachers.Count,
            d.CreatedDate
        )).ToList();

        return Result<List<DepartmentDto>>.Success(departmentDtos);
    }
}