using ApolloBank.Domain.Requests;

namespace Apollo.Application.Contracts.Application;

public interface IAuthService
{
    Task<string> SignUp(CreateAccountRequest request);
    Task<string?> SignIn(LogInRequest request);
}
