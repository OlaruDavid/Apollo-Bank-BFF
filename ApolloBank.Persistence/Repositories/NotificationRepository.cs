using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApolloBank.Persistence.Repositories;

public class NotificationRepository(ApolloBankContext context) : INotificationRepository
{
    public async Task<List<Notification>> GetByUser(Guid userId, int page, int pageSize)
    => await context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync();

    public async Task<int> GetUnreadCount(Guid userId)
    =>  await context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .CountAsync();

    public async Task AddAsync(Notification notification)
    => await context.Notifications.AddAsync(notification);
    

    public async Task<Notification?> GetById(Guid id, Guid userId)
    => await context.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

    public async Task SaveChangesAsync()
    => await context.SaveChangesAsync();
}
