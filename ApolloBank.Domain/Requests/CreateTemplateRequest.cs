namespace ApolloBank.Domain.Requests;

public class CreateTemplateRequest
{
    public required string Name { get; set; }
    public decimal Amount { get; set; }
    public string? ToPhoneNumber { get; set; }
    public string? ToIban { get; set; }
    public string? Description { get; set; }
}
