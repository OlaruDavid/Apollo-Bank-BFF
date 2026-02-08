namespace ApolloBank.Domain.Responses;

public class LoanResponse
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = default!;
    public DateTime RequestedAt { get; set; }
    public string? AdminNote { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
