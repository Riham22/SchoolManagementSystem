using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Infrastructure.Data;

namespace SchoolManagementSystem.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly ApplicationDbContext _context;

    public StudentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive, cancellationToken);
    }

    public async Task<Student?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive, cancellationToken);
    }

    public async Task<Student?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .Include(s => s.User)
            .Include(s => s.StudentClasses)
                .ThenInclude(sc => sc.Class)
                .ThenInclude(c => c.Course)
            .Include(s => s.StudentClasses)
                .ThenInclude(sc => sc.Class)
                .ThenInclude(c => c.Teacher)
                .ThenInclude(t => t.User)
            .Include(s => s.Attendances)
            .Include(s => s.Submissions)
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetStudentsInClassAsync(int classId, CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .Include(s => s.User)
            .Include(s => s.StudentClasses.Where(sc => sc.ClassId == classId && sc.IsActive))
            .Where(s => s.StudentClasses.Any(sc => sc.ClassId == classId && sc.IsActive) && s.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsStudentIdUniqueAsync(string studentId, CancellationToken cancellationToken = default)
    {
        return !await _context.Students.AnyAsync(s => s.StudentId == studentId && s.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .Include(s => s.User)
            .Where(s => s.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Student> AddAsync(Student entity, CancellationToken cancellationToken = default)
    {
        _context.Students.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Student entity, CancellationToken cancellationToken = default)
    {
        _context.Students.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Student entity, CancellationToken cancellationToken = default)
    {
        entity.IsActive = false;
        entity.UpdatedDate = DateTime.UtcNow;
        await UpdateAsync(entity, cancellationToken);
    }
}