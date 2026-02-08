using Apollo.Application.Contracts.Application;
using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Implementations;

public class UserService(IUserRepository repo) : IUserService
{
    public async Task<UserProfileResponse> GetProfile(Guid userId)
    {
        var user = await repo.GetByIdAsync(userId) ?? throw new Exception("User not found.");

        return new UserProfileResponse
        {
            Id = user.Id,
            Username = user.Username,
            EmailAddress = user.EmailAddress,
            PhoneNumber = user.PhoneNumber,
            IBAN = user.IBAN,
            Balance = user.Balance,
            Role = user.Role.ToString()
        };
    }

    public async Task UpdateProfile(Guid userId, UpdateProfileRequest request)
    {
        if (await repo.IsEmailTaken(userId, request.EmailAddress))
            throw new Exception("Email is already in use.");

        if (await repo.IsPhoneTaken(userId, request.PhoneNumber))
            throw new Exception("Phone number is already in use.");

        var user = await repo.GetByIdAsync(userId) ?? throw new Exception("User not found.");

        user.EmailAddress = request.EmailAddress;
        user.PhoneNumber = request.PhoneNumber;

        await repo.SaveChangesAsync();
    }
}
