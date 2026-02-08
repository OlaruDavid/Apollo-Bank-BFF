using ApolloBank.Domain.Enums;

namespace ApolloBank.Domain.Entities;

public class User
{
    public Guid Id { get; set; }

    public required string Username { get; set; }

    public required string PhoneNumber { get; set; }

    public required string EmailAddress { get; set; }

    public required string EncryptedPassword { get; set; }

    public string? IBAN { get; set; } = null;

    public UserRole Role { get; set; } = UserRole.User;

    public decimal Balance { get; set; } = 0;

    public AccountNumber? AccountNumber { get; set; }
}
