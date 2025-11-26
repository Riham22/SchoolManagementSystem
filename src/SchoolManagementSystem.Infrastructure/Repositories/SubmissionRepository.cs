using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Infrastructure.Data;

namespace SchoolManagementSystem.Infrastructure.Repositories;

public class SubmissionRepository : ISubmissionRepository
{
    private readonly ApplicationDbContext _context;

    public SubmissionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Submission?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Submissions
            .Include(s => s.Assignment)
            .Include(s => s.Student)
                .ThenInclude(st => st.User)
            .Include(s => s.GradedByTeacher)
                .ThenInclude(t => t.User)
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive, cancellationToken);
    }

    public async Task<Submission?> GetByStudentAndAssignmentAsync(int studentId, int assignmentId, CancellationToken cancellationToken = default)
    {
        return await _context.Submissions
            .Include(s => s.Assignment)
            .Include(s => s.Student)
            .FirstOrDefaultAsync(s => s.StudentId == studentId && s.AssignmentId == assignmentId && s.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Submission>> GetByAssignmentIdAsync(int assignmentId, CancellationToken cancellationToken = default)
    {
        return await _context.Submissions
            .Include(s => s.Student)
                .ThenInclude(st => st.User)
            .Include(s => s.GradedByTeacher)
                .ThenInclude(t => t.User)
            .Where(s => s.AssignmentId == assignmentId && s.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Submission>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await _context.Submissions
            .Include(s => s.Assignment)
                .ThenInclude(a => a.Class)
            .Include(s => s.GradedByTeacher)
                .ThenInclude(t => t.User)
            .Where(s => s.StudentId == studentId && s.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Submission>> GetGradedSubmissionsAsync(int assignmentId, CancellationToken cancellationToken = default)
    {
        return await _context.Submissions
            .Include(s => s.Student)
                .ThenInclude(st => st.User)
            .Where(s => s.AssignmentId == assignmentId && s.Grade.HasValue && s.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Submission>> GetUngradedSubmissionsAsync(int assignmentId, CancellationToken cancellationToken = default)
    {
        return await _context.Submissions
            .Include(s => s.Student)
                .ThenInclude(st => st.User)
            .Where(s => s.AssignmentId == assignmentId && !s.Grade.HasValue && s.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Submission?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Submissions
            .Include(s => s.Assignment)
                .ThenInclude(a => a.Class)
            .Include(s => s.Student)
                .ThenInclude(st => st.User)
            .Include(s => s.GradedByTeacher)
                .ThenInclude(t => t.User)
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Submission>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Submissions
            .Include(s => s.Assignment)
            .Include(s => s.Student)
                .ThenInclude(st => st.User)
            .Where(s => s.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Submission> AddAsync(Submission entity, CancellationToken cancellationToken = default)
    {
        _context.Submissions.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Submission entity, CancellationToken cancellationToken = default)
    {
        _context.Submissions.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Submission entity, CancellationToken cancellationToken = default)
    {
        entity.IsActive = false;
        entity.UpdatedDate = DateTime.UtcNow;
        await UpdateAsync(entity, cancellationToken);
    }
}