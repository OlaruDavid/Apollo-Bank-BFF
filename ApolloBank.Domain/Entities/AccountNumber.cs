namespace ApolloBank.Domain.Entities;

public class AccountNumber
{
    public int Id { get; set; } 

    public Guid UserId { get; set; }

    public User User { get; set; } = default!;
}
