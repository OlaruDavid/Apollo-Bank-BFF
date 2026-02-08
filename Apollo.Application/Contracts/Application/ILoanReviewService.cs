using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Contracts.Application;

public interface ILoanReviewService
{
    Task<List<LoanResponse>> GetAll();
    Task<LoanResponse?> GetById(Guid id);
    Task Review(Guid id, ReviewLoanRequest review);
}
