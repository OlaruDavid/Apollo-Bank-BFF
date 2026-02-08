namespace ApolloBank.Domain.Responses;

public class UserProfileResponse
{
    public Guid Id { get; set; }
    public string Username { get; set; } = default!;
    public string EmailAddress { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string IBAN { get; set; } = default!;
    public decimal Balance { get; set; }
    public string Role { get; set; } = default!;
}
