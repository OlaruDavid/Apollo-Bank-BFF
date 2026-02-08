using Apollo.Application.Contracts.Application;
using ApolloBank.API.Attribute;
using ApolloBank.Domain.Entities;
using ApolloBank.Domain.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApolloBank.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController(INotificationService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var (list, unreadCount) = await service.GetUserNotifications(userId, page, pageSize);

        return Ok(new { unreadCount, page, pageSize, data = list });
    }

    [HttpPost]
    [AuthorizeAdmin]
    public async Task<IActionResult> Create([FromBody] CreateNotificationRequest request)
    {
        var id = await service.Create(request);

        return Ok(new { id });
    }

    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await service.MarkAsRead(userId, id);

        return NoContent();
    }
}
