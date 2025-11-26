using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Infrastructure.Data;

namespace SchoolManagementSystem.Infrastructure.Repositories;

public class TeacherRepository : ITeacherRepository
{
    private readonly ApplicationDbContext _context;

    public TeacherRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Teacher?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Teachers
            .Include(t => t.User)
            .Include(t => t.Department)
            .FirstOrDefaultAsync(t => t.Id == id && t.IsActive, cancellationToken);
    }

    public async Task<Teacher?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.Teachers
            .Include(t => t.User)
            .Include(t => t.Department)
            .FirstOrDefaultAsync(t => t.UserId == userId && t.IsActive, cancellationToken);
    }

    public async Task<Teacher?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Teachers
            .Include(t => t.User)
            .Include(t => t.Department)
            .Include(t => t.Classes)
                .ThenInclude(c => c.Course)
            .Include(t => t.CreatedAssignments)
            .FirstOrDefaultAsync(t => t.Id == id && t.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Teacher>> GetTeachersByDepartmentAsync(int departmentId, CancellationToken cancellationToken = default)
    {
        return await _context.Teachers
            .Include(t => t.User)
            .Include(t => t.Department)
            .Where(t => t.DepartmentId == departmentId && t.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsEmployeeIdUniqueAsync(string employeeId, CancellationToken cancellationToken = default)
    {
        return !await _context.Teachers.AnyAsync(t => t.EmployeeId == employeeId && t.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Teacher>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Teachers
            .Include(t => t.User)
            .Include(t => t.Department)
            .Where(t => t.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Teacher> AddAsync(Teacher entity, CancellationToken cancellationToken = default)
    {
        _context.Teachers.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Teacher entity, CancellationToken cancellationToken = default)
    {
        _context.Teachers.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Teacher entity, CancellationToken cancellationToken = default)
    {
        entity.IsActive = false;
        entity.UpdatedDate = DateTime.UtcNow;
        await UpdateAsync(entity, cancellationToken);
    }
}