namespace ApolloBank.Domain.Responses;

public class TemplateResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal Amount { get; set; }
    public string? ToPhoneNumber { get; set; }
    public string? ToIban { get; set; }
    public string? Description { get; set; }
}
