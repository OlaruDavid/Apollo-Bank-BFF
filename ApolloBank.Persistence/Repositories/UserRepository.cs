using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.CalculationMethods;
using ApolloBank.Domain.Entities;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ApolloBank.Persistence.Repositories;

public class UserRepository(ApolloBankContext context) : IUserRepository
{
    public async Task<User?> SearchUser(string? username, string? phoneNumber, string? emailAddress)
    => await context.Users.AsNoTracking().FirstOrDefaultAsync(u =>
        (!string.IsNullOrEmpty(username) && u.Username == username) ||
        (!string.IsNullOrEmpty(phoneNumber) && u.PhoneNumber == phoneNumber) ||
        (!string.IsNullOrEmpty(emailAddress) && u.EmailAddress == emailAddress)
    );

    public async Task<User> AddAsync(User user)
    {
        using var transaction = await context.Database.BeginTransactionAsync();

        var connection = context.Database.GetDbConnection();

        try
        {
            await connection.OpenAsync();

            context.Users.Add(user);
            
            await context.SaveChangesAsync(); 

            var accountNumber = await connection.QuerySingleAsync<int>(
                @"INSERT INTO AccountNumbers (UserId)
                  OUTPUT INSERTED.Id
                  VALUES (@UserId);",
                new { UserId = user.Id },
                transaction: transaction.GetDbTransaction()
            );

            string iban = IbanMethod.GenerateIban(accountNumber);

            user.IBAN = iban;

            context.Users.Update(user);
            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return user;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw new Exception("Failed to create user with generated IBAN and account number.", ex);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<User?> GetByIdAsync(Guid id)
    => await context.Users.FirstOrDefaultAsync(u => u.Id == id);

    public async Task<bool> IsEmailTaken(Guid userId, string email)
    => await context.Users.AnyAsync(u => u.EmailAddress == email && u.Id != userId);

    public async Task<bool> IsPhoneTaken(Guid userId, string phone)
    => await context.Users.AnyAsync(u => u.PhoneNumber == phone && u.Id != userId);

    public async Task SaveChangesAsync()
    => await context.SaveChangesAsync();
}
