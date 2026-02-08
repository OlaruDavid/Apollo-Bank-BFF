using System.Text.Json.Serialization;

namespace ApolloBank.Domain.Requests;

public class LogInRequest
{
    [JsonPropertyName("username")]
    public string? Username { get; set; } = null;

    [JsonPropertyName("phoneNumber")]
    public string? PhoneNumber { get; set; } = null;

    [JsonPropertyName("emailAddress")]
    public string? EmailAddress { get; set; } = null;

    [JsonPropertyName("password")]
    public required string Password { get; set; }
}