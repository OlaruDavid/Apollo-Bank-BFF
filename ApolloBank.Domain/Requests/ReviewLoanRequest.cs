namespace ApolloBank.Domain.Requests;

public class ReviewLoanRequest
{
    public bool Approve { get; set; }
    public string? AdminNote { get; set; }
}
