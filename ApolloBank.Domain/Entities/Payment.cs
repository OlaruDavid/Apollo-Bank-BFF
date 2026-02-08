namespace ApolloBank.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; }

    public Guid SenderId { get; set; }
    public User Sender { get; set; } = default!;

    public Guid ReceiverId { get; set; }
    public User Receiver { get; set; } = default!;

    public decimal Amount { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public string Description { get; set; } = string.Empty;

    public Guid? ReversedPaymentId { get; set; }
}
