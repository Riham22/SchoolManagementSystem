using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.Enums;
using SchoolManagementSystem.Infrastructure.Data;

namespace SchoolManagementSystem.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly ApplicationDbContext _context;

    public AttendanceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Attendance?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Attendances
            .Include(a => a.Student)
                .ThenInclude(s => s.User)
            .Include(a => a.Class)
            .Include(a => a.MarkedByTeacher)
                .ThenInclude(t => t.User)
            .FirstOrDefaultAsync(a => a.Id == id && a.IsActive, cancellationToken);
    }

    public async Task<Attendance?> GetByStudentAndDateAsync(int studentId, int classId, DateOnly date, CancellationToken cancellationToken = default)
    {
        return await _context.Attendances
            .Include(a => a.Student)
            .Include(a => a.Class)
            .FirstOrDefaultAsync(a => a.StudentId == studentId && a.ClassId == classId && a.Date == date && a.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Attendance>> GetByClassAndDateAsync(int classId, DateOnly date, CancellationToken cancellationToken = default)
    {
        return await _context.Attendances
            .Include(a => a.Student)
                .ThenInclude(s => s.User)
            .Where(a => a.ClassId == classId && a.Date == date && a.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Attendance>> GetStudentAttendanceAsync(int studentId, int classId, CancellationToken cancellationToken = default)
    {
        return await _context.Attendances
            .Include(a => a.Class)
            .Include(a => a.MarkedByTeacher)
                .ThenInclude(t => t.User)
            .Where(a => a.StudentId == studentId && a.ClassId == classId && a.IsActive)
            .OrderBy(a => a.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Attendance>> GetClassAttendanceAsync(int classId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
    {
        return await _context.Attendances
            .Include(a => a.Student)
                .ThenInclude(s => s.User)
            .Where(a => a.ClassId == classId && a.Date >= startDate && a.Date <= endDate && a.IsActive)
            .OrderBy(a => a.Date)
            .ThenBy(a => a.Student.User.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<int, AttendanceSummary>> GetAttendanceSummaryAsync(int classId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
    {
        var attendances = await _context.Attendances
            .Where(a => a.ClassId == classId && a.Date >= startDate && a.Date <= endDate && a.IsActive)
            .GroupBy(a => a.StudentId)
            .Select(g => new
            {
                StudentId = g.Key,
                Present = g.Count(a => a.Status == AttendanceStatus.Present),
                Absent = g.Count(a => a.Status == AttendanceStatus.Absent),
                Late = g.Count(a => a.Status == AttendanceStatus.Late),
                Total = g.Count()
            })
            .ToListAsync(cancellationToken);

        var summary = new Dictionary<int, AttendanceSummary>();
        foreach (var item in attendances)
        {
            var percentage = item.Total > 0 ? (decimal)item.Present / item.Total * 100 : 0;
            summary[item.StudentId] = new AttendanceSummary(item.Present, item.Absent, item.Late, percentage);
        }

        return summary;
    }

    public async Task<IEnumerable<Attendance>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Attendances
            .Include(a => a.Student)
                .ThenInclude(s => s.User)
            .Include(a => a.Class)
            .Where(a => a.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Attendance> AddAsync(Attendance entity, CancellationToken cancellationToken = default)
    {
        _context.Attendances.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Attendance entity, CancellationToken cancellationToken = default)
    {
        _context.Attendances.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Attendance entity, CancellationToken cancellationToken = default)
    {
        entity.IsActive = false;
        entity.UpdatedDate = DateTime.UtcNow;
        await UpdateAsync(entity, cancellationToken);
    }
}