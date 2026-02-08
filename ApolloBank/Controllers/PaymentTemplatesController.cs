using Apollo.Application.Contracts.Application;
using ApolloBank.Domain.Requests;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApolloBank.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentTemplatesController(ITemplateService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await service.GetAll(userId);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await service.GetById(userId, id);

        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTemplateRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var id = await service.Create(userId, request);

        return Ok(new { id });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await service.Delete(userId, id);

        return NoContent();
    }
}
