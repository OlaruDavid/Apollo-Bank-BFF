using ApolloBank.Domain.Entities;

namespace Apollo.Application.Contracts.Persistence;

public interface INotificationRepository
{
    Task<List<Notification>> GetByUser(Guid userId, int page, int pageSize);
    Task<int> GetUnreadCount(Guid userId);
    Task AddAsync(Notification notification);
    Task<Notification?> GetById(Guid id, Guid userId);
    Task SaveChangesAsync();
}
