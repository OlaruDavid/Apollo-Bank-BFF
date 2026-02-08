namespace ApolloBank.Domain.Requests;

public class UpdateProfileRequest
{
    public required string EmailAddress { get; set; }
    public required string PhoneNumber { get; set; }
}
