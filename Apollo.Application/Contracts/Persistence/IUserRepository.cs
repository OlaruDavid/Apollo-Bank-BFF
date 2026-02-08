using ApolloBank.Domain.Entities;

namespace Apollo.Application.Contracts.Persistence;

public interface IUserRepository
{
    Task<User?> SearchUser(string? username, string? phoneNumber, string? emailAddress);
    Task<User> AddAsync(User user);
    Task<User?> GetByIdAsync(Guid id);
    Task<bool> IsEmailTaken(Guid userId, string email);
    Task<bool> IsPhoneTaken(Guid userId, string phone);
    Task SaveChangesAsync();
}
