using Apollo.Application.Contracts.Application;
using ApolloBank.API.Attribute;
using Microsoft.AspNetCore.Mvc;

namespace ApolloBank.API.Controllers;

[ApiController]
[Route("api/admin/payments")]
[AuthorizeAdmin]
public class AdminPaymentsController(IPaymentReversalService reversalService) : ControllerBase
{
    [HttpPost("{id:guid}/reverse")]
    public async Task<IActionResult> Reverse(Guid id)
    {
        try
        {
            await reversalService.ReversePayment(id);
            return Ok(new { message = "Payment successfully reversed." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
