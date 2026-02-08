namespace ApolloBank.Domain.Requests;

public class CreateNotificationRequest
{
    public required Guid UserId { get; set; }
    public required string Title { get; set; }
    public required string Message { get; set; }
    public required string Url { get; set; }
}
