using ApolloBank.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace ApolloBank.API.Attribute;

public class AuthorizeAdminAttribute : AuthorizeAttribute
{
    public AuthorizeAdminAttribute() => Roles = UserRole.Admin.ToString();
}
