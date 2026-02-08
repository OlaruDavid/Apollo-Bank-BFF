using Apollo.Application.Contracts.Application;
using Apollo.Application.Contracts.Infrastructure;
using ApolloBank.Domain.Entities;
using ApolloBank.Domain.Enums;
using ApolloBank.Domain.Requests;
using ApolloBank.Infrastructure.Implementations;
using Microsoft.AspNetCore.Mvc;

namespace ApolloBank.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService, ITokenService tokenService) : ControllerBase
{
    [HttpPost("signup")]
    public async Task<IActionResult> SignUp([FromQuery] CreateAccountRequest req)
    {
        return Ok(await authService.SignUp(req));
    }

    [HttpPost("signin")]
    public async Task<IActionResult> SignIn(LogInRequest req)
    {
        var token = await authService.SignIn(req);

        if (token == null)
            return Unauthorized("Invalid credentials.");

        return Ok(new { Token = token });
    }

    [HttpGet("generate-token")]
    public IActionResult GenerateTestToken([FromQuery] bool admin = false)
    {
        var role = admin ? UserRole.Admin : UserRole.User;

        var testUser = new User
        {
            Id = Guid.NewGuid(),
            Username = admin ? "admin_test" : "user_test",
            PhoneNumber = "0700000000",
            EmailAddress = $"{role.ToString().ToLower()}@test.com",
            Role = role,
            EncryptedPassword = "unused" 
        };

        var token = tokenService.GenerateToken(testUser);
        return Ok(new { token, role = role.ToString() });
    }
}
