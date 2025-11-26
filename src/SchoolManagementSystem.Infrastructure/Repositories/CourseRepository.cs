using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Infrastructure.Data;

namespace SchoolManagementSystem.Infrastructure.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly ApplicationDbContext _context;

    public CourseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Courses
            .Include(c => c.Department)
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive, cancellationToken);
    }

    public async Task<bool> IsCourseCodeUniqueAsync(string code, int? departmentId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Courses.Where(c => c.Code == code && c.IsActive);

        if (departmentId.HasValue)
        {
            query = query.Where(c => c.DepartmentId == departmentId.Value);
        }

        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<IEnumerable<Course>> GetByDepartmentIdAsync(int departmentId, CancellationToken cancellationToken = default)
    {
        return await _context.Courses
            .Include(c => c.Department)
            .Where(c => c.DepartmentId == departmentId && c.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Course?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Courses
            .Include(c => c.Department)
            .Include(c => c.Classes)
                .ThenInclude(cl => cl.Teacher)
                .ThenInclude(t => t.User)
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Course>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Courses
            .Include(c => c.Department)
            .Include(c => c.Classes)
            .Where(c => c.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Course>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Courses
            .Include(c => c.Department)
            .Where(c => c.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Course> AddAsync(Course entity, CancellationToken cancellationToken = default)
    {
        _context.Courses.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Course entity, CancellationToken cancellationToken = default)
    {
        _context.Courses.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Course entity, CancellationToken cancellationToken = default)
    {
        entity.IsActive = false;
        entity.UpdatedDate = DateTime.UtcNow;
        await UpdateAsync(entity, cancellationToken);
    }
}