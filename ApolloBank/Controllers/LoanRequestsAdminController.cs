using Apollo.Application.Contracts.Application;
using ApolloBank.API.Attribute;
using ApolloBank.Domain.Requests;
using Microsoft.AspNetCore.Mvc;

namespace ApolloBank.API.Controllers;

[ApiController]
[Route("api/admin/loan-requests")]
[AuthorizeAdmin]
public class LoanRequestsAdminController(ILoanReviewService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await service.GetAll();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await service.GetById(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Review(Guid id, [FromBody] ReviewLoanRequest request)
    {
        try
        {
            await service.Review(id, request);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
