using System.Text.Json.Serialization;

namespace ApolloBank.Domain.Requests;

public class CreateAccountRequest
{
    [JsonPropertyName("username")]
    public required string Username { get; set; }

    [JsonPropertyName("phoneNumber")]
    public required string PhoneNumber { get; set; }

    [JsonPropertyName("emailAddress")]
    public required string EmailAddress { get; set; }

    [JsonPropertyName("password")]
    public required string Password { get; set; }
}