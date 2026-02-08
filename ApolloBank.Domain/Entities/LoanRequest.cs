using ApolloBank.Domain.Enums;

namespace ApolloBank.Domain.Entities;

public class LoanRequest
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public decimal Amount { get; set; }
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    public LoanStatus Status { get; set; } = LoanStatus.Pending;

    public string? AdminNote { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
