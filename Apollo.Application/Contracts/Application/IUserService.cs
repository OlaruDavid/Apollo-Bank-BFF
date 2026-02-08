using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Contracts.Application;

public interface IUserService
{
    Task<UserProfileResponse> GetProfile(Guid userId);
    Task UpdateProfile(Guid userId, UpdateProfileRequest request);
}
