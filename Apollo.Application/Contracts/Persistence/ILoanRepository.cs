using ApolloBank.Domain.Entities;

namespace Apollo.Application.Contracts.Persistence;

public interface ILoanRepository
{
    Task AddAsync(LoanRequest loan);
    Task<List<LoanRequest>> GetByUser(Guid userId);
    Task<LoanRequest?> GetById(Guid userId, Guid loanId);
    Task SaveChangesAsync();

    Task<List<LoanRequest>> GetAll();
    Task<LoanRequest?> GetById(Guid loanId);
}
