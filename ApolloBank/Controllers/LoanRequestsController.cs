using Apollo.Application.Contracts.Application;
using ApolloBank.Domain.Requests;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApolloBank.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoanRequestsController(ILoanService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLoanRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        try
        {
            var id = await service.CreateLoan(userId, request);

            return Ok(new { id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await service.GetUserLoans(userId);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await service.GetUserLoanById(userId, id);

        return result == null ? NotFound() : Ok(result);
    }
}
