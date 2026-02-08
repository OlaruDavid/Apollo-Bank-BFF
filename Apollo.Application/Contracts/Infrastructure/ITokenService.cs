using ApolloBank.Domain.Entities;

namespace Apollo.Application.Contracts.Infrastructure;

public interface ITokenService
{
    string GenerateToken(User user);
}
