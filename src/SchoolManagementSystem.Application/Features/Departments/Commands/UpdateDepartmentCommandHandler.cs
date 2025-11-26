using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Departments.Commands;

public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, Result<DepartmentDto>>
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ITeacherRepository _teacherRepository;

    public UpdateDepartmentCommandHandler(
        IDepartmentRepository departmentRepository,
        ITeacherRepository teacherRepository)
    {
        _departmentRepository = departmentRepository;
        _teacherRepository = teacherRepository;
    }

    public async Task<Result<DepartmentDto>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department == null)
        {
            return Result<DepartmentDto>.Failure("Department not found.");
        }


        if (department.Name != request.Name &&
            !await _departmentRepository.IsDepartmentNameUniqueAsync(request.Name, cancellationToken))
        {
            return Result<DepartmentDto>.Failure("Department name must be unique.");
        }


        if (request.HeadOfDepartmentId.HasValue)
        {
            var teacher = await _teacherRepository.GetByIdAsync(request.HeadOfDepartmentId.Value, cancellationToken);
            if (teacher == null)
            {
                return Result<DepartmentDto>.Failure("Specified Head of Department does not exist.");
            }
        }

        department.Name = request.Name;
        department.Description = request.Description;
        department.HeadOfDepartmentId = request.HeadOfDepartmentId;
        department.UpdatedDate = DateTime.UtcNow;

        await _departmentRepository.UpdateAsync(department, cancellationToken);

        var updatedDepartment = await _departmentRepository.GetWithDetailsAsync(department.Id, cancellationToken);

        var departmentDto = new DepartmentDto(
            updatedDepartment!.Id,
            updatedDepartment.Name,
            updatedDepartment.Description,
            updatedDepartment.HeadOfDepartmentId,
            updatedDepartment.HeadOfDepartment?.User?.Name ?? "Not Assigned",
            updatedDepartment.Courses.Count,
            updatedDepartment.Teachers.Count,
            updatedDepartment.CreatedDate
        );

        return Result<DepartmentDto>.Success(departmentDto);
    }
}