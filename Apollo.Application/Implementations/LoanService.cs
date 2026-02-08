using Apollo.Application.Contracts.Application;
using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Entities;
using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Implementations;

public class LoanService(ILoanRepository repo) : ILoanService
{
    public async Task<Guid> CreateLoan(Guid userId, CreateLoanRequest request)
    {
        if (request.Amount <= 0)
            throw new Exception("Amount must be positive.");

        var loan = new LoanRequest
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Amount = request.Amount
        };

        await repo.AddAsync(loan);
        await repo.SaveChangesAsync();

        return loan.Id;
    }

    public async Task<List<LoanResponse>> GetUserLoans(Guid userId)
    {
        var list = await repo.GetByUser(userId);

        return list.Select(l => new LoanResponse
        {
            Id = l.Id,
            Amount = l.Amount,
            Status = l.Status.ToString(),
            RequestedAt = l.RequestedAt,
            AdminNote = l.AdminNote,
            ReviewedAt = l.ReviewedAt
        }).ToList();
    }

    public async Task<LoanResponse?> GetUserLoanById(Guid userId, Guid loanId)
    {
        var l = await repo.GetById(userId, loanId);
        if (l == null) return null;

        return new LoanResponse
        {
            Id = l.Id,
            Amount = l.Amount,
            Status = l.Status.ToString(),
            RequestedAt = l.RequestedAt,
            AdminNote = l.AdminNote,
            ReviewedAt = l.ReviewedAt
        };
    }
}
