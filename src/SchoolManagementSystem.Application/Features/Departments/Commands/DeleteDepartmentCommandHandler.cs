using MediatR;
using SchoolManagementSystem.Application.Models;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.Application.Features.Departments.Commands;

public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, Result>
{
    private readonly IDepartmentRepository _departmentRepository;

    public DeleteDepartmentCommandHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<Result> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetWithDetailsAsync(request.DepartmentId, cancellationToken);
        if (department == null)
        {
            return Result.Failure("Department not found.");
        }


        if (department.Courses.Any())
        {
            return Result.Failure("Cannot delete department that has courses. Please reassign or delete the courses first.");
        }


        if (department.Teachers.Any())
        {
            return Result.Failure("Cannot delete department that has teachers. Please reassign the teachers first.");
        }

        await _departmentRepository.DeleteAsync(department, cancellationToken);
        return Result.Success();
    }
}