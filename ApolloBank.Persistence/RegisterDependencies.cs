using Apollo.Application.Contracts.Persistence;
using ApolloBank.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApolloBank.Persistence;

public static class RegisterDependencies
{
    public static IServiceCollection AddPersistenceDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<ILoanRepository, LoanRepository>()
            .AddScoped<IPaymentRepository, PaymentRepository>()
            .AddScoped<ITemplateRepository, TemplateRepository>()
            .AddScoped<INotificationRepository, NotificationRepository>();

        services.AddDbContext<ApolloBankContext>(options => options.UseSqlServer(configuration.GetConnectionString("Default")));

        return services;
    }
}
