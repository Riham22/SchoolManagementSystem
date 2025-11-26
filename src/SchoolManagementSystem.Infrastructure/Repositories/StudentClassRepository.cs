using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Infrastructure.Data;

namespace SchoolManagementSystem.Infrastructure.Repositories;

public class StudentClassRepository : IStudentClassRepository
{
    private readonly ApplicationDbContext _context;

    public StudentClassRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StudentClass?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.StudentClasses
            .Include(sc => sc.Student)
                .ThenInclude(s => s.User)
            .Include(sc => sc.Class)
            .FirstOrDefaultAsync(sc => sc.Id == id && sc.IsActive, cancellationToken);
    }

    public async Task<StudentClass?> GetByStudentAndClassAsync(int studentId, int classId, CancellationToken cancellationToken = default)
    {
        return await _context.StudentClasses
            .Include(sc => sc.Student)
            .Include(sc => sc.Class)
            .FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.ClassId == classId && sc.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<StudentClass>> GetByClassIdAsync(int classId, CancellationToken cancellationToken = default)
    {
        return await _context.StudentClasses
            .Include(sc => sc.Student)
                .ThenInclude(s => s.User)
            .Where(sc => sc.ClassId == classId && sc.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<StudentClass>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await _context.StudentClasses
            .Include(sc => sc.Class)
                .ThenInclude(c => c.Course)
            .Include(sc => sc.Class)
                .ThenInclude(c => c.Teacher)
                .ThenInclude(t => t.User)
            .Where(sc => sc.StudentId == studentId && sc.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetStudentCountInClassAsync(int classId, CancellationToken cancellationToken = default)
    {
        return await _context.StudentClasses
            .CountAsync(sc => sc.ClassId == classId && sc.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<StudentClass>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.StudentClasses
            .Include(sc => sc.Student)
                .ThenInclude(s => s.User)
            .Include(sc => sc.Class)
            .Where(sc => sc.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<StudentClass> AddAsync(StudentClass entity, CancellationToken cancellationToken = default)
    {
        _context.StudentClasses.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(StudentClass entity, CancellationToken cancellationToken = default)
    {
        _context.StudentClasses.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(StudentClass entity, CancellationToken cancellationToken = default)
    {
        entity.IsActive = false;
        entity.UpdatedDate = DateTime.UtcNow;
        await UpdateAsync(entity, cancellationToken);
    }
}