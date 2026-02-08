using Apollo.Application.Contracts.Application;
using Apollo.Application.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace Apollo.Application;

public static class RegisterDependencies
{
    public static IServiceCollection AddApplicationDependencies(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>()
                .AddScoped<ILoanReviewService, LoanReviewService>()
                .AddScoped<ILoanService, LoanService>()
                .AddScoped<INotificationService, NotificationService>()
                .AddScoped<IPaymentService, PaymentService>()
                .AddScoped<IPaymentReversalService, PaymentReversalService>()
                .AddScoped<ITemplateService, TemplateService>()
                .AddScoped<IUserService, UserService>()
                .AddSignalR();

        return services;
    }
}
