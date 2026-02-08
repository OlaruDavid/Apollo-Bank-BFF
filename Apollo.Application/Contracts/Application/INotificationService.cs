using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Contracts.Application;

public interface INotificationService
{
    Task<(List<NotificationResponse> Notifications, int UnreadCount)> GetUserNotifications(Guid userId, int page, int pageSize);
    Task<Guid> Create(CreateNotificationRequest request);
    Task MarkAsRead(Guid userId, Guid notificationId);
}
