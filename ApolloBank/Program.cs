using Apollo.Application;
using Apollo.Application.Hubs;
using ApolloBank.API.Helpers;
using ApolloBank.Infrastructure;
using ApolloBank.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSwaggerDocumentation();

builder.Services.AddApplicationDependencies();
builder.Services.AddInfrastructureDependencies();
builder.Services.AddPersistenceDependencies(builder.Configuration);
builder.Services.AddSignalR();

builder.Services.AddAuthenticationJwt(builder.Configuration);

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();