namespace ApolloBank.Domain.Entities;

public class PaymentTemplate
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string? ToPhoneNumber { get; set; }
    public string? ToIban { get; set; }

    public decimal Amount { get; set; }
    public string? Description { get; set; }
}
