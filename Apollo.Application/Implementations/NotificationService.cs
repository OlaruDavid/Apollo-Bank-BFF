using Apollo.Application.Contracts.Application;
using Apollo.Application.Contracts.Persistence;
using Apollo.Application.Hubs;
using ApolloBank.Domain.Entities;
using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;
using Microsoft.AspNetCore.SignalR;

namespace Apollo.Application.Implementations;

public class NotificationService(INotificationRepository repo, IHubContext<NotificationHub> hubContext) : INotificationService
{
    public async Task<(List<NotificationResponse> Notifications, int UnreadCount)> GetUserNotifications(Guid userId, int page, int pageSize)
    {
        var list = await repo.GetByUser(userId, page, pageSize);

        var unreadCount = await repo.GetUnreadCount(userId);

        var result = list.Select(n => new NotificationResponse
        {
            Id = n.Id,
            Title = n.Title,
            Message = n.Message,
            Url = n.Url,
            CreatedAt = n.CreatedAt,
            IsRead = n.IsRead
        }).ToList();

        return (result, unreadCount);
    }

    public async Task<Guid> Create(CreateNotificationRequest request)
    {
        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Title = request.Title,
            Message = request.Message,
            Url = request.Url,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await repo.AddAsync(notification);
        await repo.SaveChangesAsync();

        await hubContext.Clients.User(request.UserId.ToString())
            .SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                title = notification.Title,
                message = notification.Message,
                url = notification.Url,
                createdAt = notification.CreatedAt
            });

        return notification.Id;
    }

    public async Task MarkAsRead(Guid userId, Guid notificationId)
    {
        var notif = await repo.GetById(notificationId, userId) ?? throw new Exception("Notification not found.");

        if (!notif.IsRead)
        {
            notif.IsRead = true;
            await repo.SaveChangesAsync();
        }
    }
}
