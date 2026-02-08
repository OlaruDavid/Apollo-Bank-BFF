using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;

namespace ApolloBank.API.Helpers;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

                document.Components.SecuritySchemes.Add(
                    JwtBearerDefaults.AuthenticationScheme,
                    new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = JwtBearerDefaults.AuthenticationScheme.ToLower(),
                        BearerFormat = "JWT",
                        Description = "Enter JWT Bearer token like: Bearer {your token}",
                        Name = "Authorization",
                        In = ParameterLocation.Header
                    });

                document.Security =
                [
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme),
                            []
                        }
                    }
                ];

                document.SetReferenceHostDocument();

                document.Info = new OpenApiInfo
                {
                    Title = "ApolloBank API",
                    Version = "v1",
                    Description = "ApolloBank REST API with JWT Authentication"
                };

                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        app.MapOpenApi();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "ApolloBank API v1");
            options.RoutePrefix = string.Empty; 
            options.DocumentTitle = "ApolloBank API Documentation";
        });

        return app;
    }
}