using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Departments.Commands;

public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result<DepartmentDto>>
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ITeacherRepository _teacherRepository;

    public CreateDepartmentCommandHandler(
        IDepartmentRepository departmentRepository,
        ITeacherRepository teacherRepository)
    {
        _departmentRepository = departmentRepository;
        _teacherRepository = teacherRepository;
    }

    public async Task<Result<DepartmentDto>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {

        if (await _departmentRepository.IsDepartmentNameUniqueAsync(request.Name, cancellationToken))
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

        var department = new Department
        {
            Name = request.Name,
            Description = request.Description,
            HeadOfDepartmentId = request.HeadOfDepartmentId
        };

        await _departmentRepository.AddAsync(department, cancellationToken);

        var departmentDto = new DepartmentDto(
            department.Id,
            department.Name,
            department.Description,
            department.HeadOfDepartmentId,
            "Not Assigned", 
            0, 0,  
            department.CreatedDate
        );

        return Result<DepartmentDto>.Success(departmentDto);
    }
}