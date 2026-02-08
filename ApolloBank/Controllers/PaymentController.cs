using Apollo.Application.Contracts.Application;
using Apollo.Application.Implementations;
using ApolloBank.Domain.Requests;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApolloBank.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentController(IPaymentService paymentService) : ControllerBase
{
    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] SendPaymentRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        try
        {
            await paymentService.SendPayment(userId, request);

            return Ok(new { message = "Payment sent successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var (payments, total) = await paymentService.GetUserPaymentsAsync(userId, page, pageSize);

        return Ok(new
        {
            total,
            page,
            pageSize,
            data = payments
        });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var payment = await paymentService.GetPaymentByIdAsync(userId, id);

        if (payment == null)
            return NotFound();

        return Ok(payment);
    }

}
