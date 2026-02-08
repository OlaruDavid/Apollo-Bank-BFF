using Apollo.Application.Contracts.Application;
using Apollo.Application.Contracts.Infrastructure;
using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Entities;
using ApolloBank.Domain.Enums;
using ApolloBank.Domain.Requests;

namespace Apollo.Application.Implementations;

public class AuthService(IUserRepository userRepo, IAesEncryptionService aes, ITokenService tokenService) : IAuthService
{
    public async Task<string> SignUp(CreateAccountRequest request)
    {
       var existingUser = await userRepo.SearchUser(
            request.Username,
            request.PhoneNumber,
            request.EmailAddress
       );

        if (existingUser != null)
            throw new Exception("Username already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            PhoneNumber = request.PhoneNumber,
            EmailAddress = request.EmailAddress,
            EncryptedPassword = aes.Encrypt(request.Password),
            Role = UserRole.User
        };

        await userRepo.AddAsync(user);

        return tokenService.GenerateToken(user);
    }

    public async Task<string?> SignIn(LogInRequest request)
    {
        var user = await userRepo.SearchUser(
           request.Username,
           request.PhoneNumber,
           request.EmailAddress
        );

        if (user == null)
            return null;

        var decrypted = aes.Decrypt(user.EncryptedPassword);

        if (decrypted != request.Password)
            return null;

        return tokenService.GenerateToken(user);
    }
}
