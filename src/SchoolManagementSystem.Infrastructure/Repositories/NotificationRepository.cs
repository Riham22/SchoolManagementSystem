using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Domain.Common;
using SchoolManagementSystem.Domain.Entities;
using SchoolManagementSystem.Domain.Enums;
using SchoolManagementSystem.Infrastructure.Data;

namespace SchoolManagementSystem.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly ApplicationDbContext _context;

    public NotificationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Notification?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Notifications
            .Include(n => n.Recipient)
            .FirstOrDefaultAsync(n => n.Id == id && n.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<Notification>> GetByRecipientIdAsync(int recipientId, CancellationToken cancellationToken = default)
    {
        return await _context.Notifications
            .Where(n => n.RecipientId == recipientId && n.IsActive)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Notification>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken = default)
    {
        return await _context.Notifications
            .Where(n => n.RecipientRole == role && n.RecipientId == null && n.IsActive)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(int? recipientId, CancellationToken cancellationToken = default)
    {
        var query = _context.Notifications.Where(n => !n.IsRead && n.IsActive);

        if (recipientId.HasValue)
        {
            query = query.Where(n => n.RecipientId == recipientId.Value);
        }
        else
        {
            query = query.Where(n => n.RecipientId == null);
        }

        return await query
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.IsActive, cancellationToken);

        if (notification != null)
        {
            notification.IsRead = true;
            notification.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task MarkMultipleAsReadAsync(IEnumerable<int> notificationIds, CancellationToken cancellationToken = default)
    {
        var notifications = await _context.Notifications
            .Where(n => notificationIds.Contains(n.Id) && n.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.UpdatedDate = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Notification>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Notifications
            .Include(n => n.Recipient)
            .Where(n => n.IsActive)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Notification> AddAsync(Notification entity, CancellationToken cancellationToken = default)
    {
        _context.Notifications.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Notification entity, CancellationToken cancellationToken = default)
    {
        _context.Notifications.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Notification entity, CancellationToken cancellationToken = default)
    {
        entity.IsActive = false;
        entity.UpdatedDate = DateTime.UtcNow;
        await UpdateAsync(entity, cancellationToken);
    }
}