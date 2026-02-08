using System.Text.Json.Serialization;

namespace ApolloBank.Domain.Requests;

public class SendPaymentRequest
{
    [JsonPropertyName("amount")]
    public required decimal Amount { get; set; }

    [JsonPropertyName("toPhoneNumber")]
    public string? ToPhoneNumber { get; set; }

    [JsonPropertyName("toIban")]
    public string? ToIban { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
