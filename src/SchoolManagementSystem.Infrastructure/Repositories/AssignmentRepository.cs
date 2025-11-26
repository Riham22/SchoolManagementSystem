using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Infrastructure.Data;

namespace SchoolManagementSystem.Infrastructure.Repositories;

public class AssignmentRepository : IAssignmentRepository
{
    private readonly ApplicationDbContext _context;

    public AssignmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Assignment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Assignments
            .Include(a => a.Class)
            .Include(a => a.CreatedByTeacher)
                .ThenInclude(t => t.User)
            .FirstOrDefaultAsync(a => a.Id == id && a.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Assignment>> GetByClassIdAsync(int classId, CancellationToken cancellationToken = default)
    {
        return await _context.Assignments
            .Include(a => a.Class)
            .Include(a => a.CreatedByTeacher)
                .ThenInclude(t => t.User)
            .Where(a => a.ClassId == classId && a.IsActive)
            .OrderByDescending(a => a.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Assignment>> GetByTeacherIdAsync(int teacherId, CancellationToken cancellationToken = default)
    {
        return await _context.Assignments
            .Include(a => a.Class)
                .ThenInclude(c => c.Course)
            .Where(a => a.CreatedByTeacherId == teacherId && a.IsActive)
            .OrderByDescending(a => a.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Assignment?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Assignments
            .Include(a => a.Class)
                .ThenInclude(c => c.Course)
            .Include(a => a.CreatedByTeacher)
                .ThenInclude(t => t.User)
            .Include(a => a.Submissions)
                .ThenInclude(s => s.Student)
                .ThenInclude(st => st.User)
            .FirstOrDefaultAsync(a => a.Id == id && a.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Assignment>> GetAssignmentsDueSoonAsync(DateTime dueDate, CancellationToken cancellationToken = default)
    {
        return await _context.Assignments
            .Include(a => a.Class)
            .Include(a => a.CreatedByTeacher)
                .ThenInclude(t => t.User)
            .Where(a => a.DueDate <= dueDate && a.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Assignment>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Assignments
            .Include(a => a.Class)
            .Include(a => a.CreatedByTeacher)
                .ThenInclude(t => t.User)
            .Where(a => a.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Assignment> AddAsync(Assignment entity, CancellationToken cancellationToken = default)
    {
        _context.Assignments.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Assignment entity, CancellationToken cancellationToken = default)
    {
        _context.Assignments.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Assignment entity, CancellationToken cancellationToken = default)
    {
        entity.IsActive = false;
        entity.UpdatedDate = DateTime.UtcNow;
        await UpdateAsync(entity, cancellationToken);
    }
}