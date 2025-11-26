using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Infrastructure.Data;

namespace SchoolManagementSystem.Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly ApplicationDbContext _context;

    public DepartmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Department?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .Include(d => d.HeadOfDepartment)
                .ThenInclude(hod => hod.User)
            .FirstOrDefaultAsync(d => d.Id == id && d.IsActive, cancellationToken);
    }

    public async Task<bool> IsDepartmentNameUniqueAsync(string name, CancellationToken cancellationToken = default)
    {
        return !await _context.Departments.AnyAsync(d => d.Name == name && d.IsActive, cancellationToken);
    }

    public async Task<Department?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .Include(d => d.HeadOfDepartment)
                .ThenInclude(hod => hod.User)
            .Include(d => d.Teachers)
                .ThenInclude(t => t.User)
            .Include(d => d.Courses)
            .FirstOrDefaultAsync(d => d.Id == id && d.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Department>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .Include(d => d.HeadOfDepartment)
                .ThenInclude(hod => hod.User)
            .Include(d => d.Courses)
            .Where(d => d.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Department>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .Include(d => d.HeadOfDepartment)
                .ThenInclude(hod => hod.User)
            .Where(d => d.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Department> AddAsync(Department entity, CancellationToken cancellationToken = default)
    {
        _context.Departments.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Department entity, CancellationToken cancellationToken = default)
    {
        _context.Departments.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Department entity, CancellationToken cancellationToken = default)
    {
        entity.IsActive = false;
        entity.UpdatedDate = DateTime.UtcNow;
        await UpdateAsync(entity, cancellationToken);
    }
}