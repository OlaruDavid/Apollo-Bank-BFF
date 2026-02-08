using Apollo.Application.Contracts.Infrastructure;
using ApolloBank.Infrastructure.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace ApolloBank.Infrastructure;

public static class RegsiterDependencies
{
    public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services)
    {
        services
            .AddSingleton<IAesEncryptionService, AesEncryptionService>()
            .AddSingleton<ITokenService, TokenService>();

        return services;
    }
}
