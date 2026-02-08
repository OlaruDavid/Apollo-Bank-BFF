using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Contracts.Application;

public interface ILoanService
{
    Task<Guid> CreateLoan(Guid userId, CreateLoanRequest request);
    Task<List<LoanResponse>> GetUserLoans(Guid userId);
    Task<LoanResponse?> GetUserLoanById(Guid userId, Guid loanId);
}
