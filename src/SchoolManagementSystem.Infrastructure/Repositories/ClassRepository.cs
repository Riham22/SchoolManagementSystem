using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Infrastructure.Data;

namespace SchoolManagementSystem.Infrastructure.Repositories;

public class ClassRepository : IClassRepository
{
    private readonly ApplicationDbContext _context;

    public ClassRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Class?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Classes
            .Include(c => c.Course)
            .Include(c => c.Teacher)
                .ThenInclude(t => t.User)
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Class>> GetByTeacherIdAsync(int teacherId, CancellationToken cancellationToken = default)
    {
        return await _context.Classes
            .Include(c => c.Course)
            .Include(c => c.Teacher)
                .ThenInclude(t => t.User)
            .Where(c => c.TeacherId == teacherId && c.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Class>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await _context.Classes
            .Include(c => c.Course)
            .Include(c => c.Teacher)
                .ThenInclude(t => t.User)
            .Where(c => c.StudentClasses.Any(sc => sc.StudentId == studentId && sc.IsActive) && c.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Class>> GetActiveClassesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Classes
            .Include(c => c.Course)
            .Include(c => c.Teacher)
                .ThenInclude(t => t.User)
            .Where(c => c.IsActive && c.EndDate >= DateOnly.FromDateTime(DateTime.UtcNow))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsStudentEnrolledAsync(int studentId, int classId, CancellationToken cancellationToken = default)
    {
        return await _context.StudentClasses
            .AnyAsync(sc => sc.StudentId == studentId && sc.ClassId == classId && sc.IsActive, cancellationToken);
    }

    public async Task<Class?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Classes
            .Include(c => c.Course)
            .Include(c => c.Teacher)
                .ThenInclude(t => t.User)
            .Include(c => c.StudentClasses)
                .ThenInclude(sc => sc.Student)
                .ThenInclude(s => s.User)
            .Include(c => c.Assignments)
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Class>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default)
    {
        return await _context.Classes
            .Include(c => c.Course)
            .Include(c => c.Teacher)
                .ThenInclude(t => t.User)
            .Where(c => c.CourseId == courseId && c.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Class>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Classes
            .Include(c => c.Course)
            .Include(c => c.Teacher)
                .ThenInclude(t => t.User)
            .Where(c => c.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Class> AddAsync(Class entity, CancellationToken cancellationToken = default)
    {
        _context.Classes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Class entity, CancellationToken cancellationToken = default)
    {
        _context.Classes.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Class entity, CancellationToken cancellationToken = default)
    {
        entity.IsActive = false;
        entity.UpdatedDate = DateTime.UtcNow;
        await UpdateAsync(entity, cancellationToken);
    }
}