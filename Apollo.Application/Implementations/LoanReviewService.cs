using Apollo.Application.Contracts.Application;
using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Enums;
using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Implementations;

public class LoanReviewService(ILoanRepository repo) : ILoanReviewService
{
    public async Task<List<LoanResponse>> GetAll()
    {
        var loans = await repo.GetAll();

        return loans.Select(l => new LoanResponse
        {
            Id = l.Id,
            Amount = l.Amount,
            Status = l.Status.ToString(),
            RequestedAt = l.RequestedAt,
            AdminNote = l.AdminNote,
            ReviewedAt = l.ReviewedAt
        }).ToList();
    }

    public async Task<LoanResponse?> GetById(Guid id)
    {
        var l = await repo.GetById(id);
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

    public async Task Review(Guid id, ReviewLoanRequest review)
    {
        var loan = await repo.GetById(id) ?? throw new Exception("Loan request not found.");

        if (loan.Status != LoanStatus.Pending)
            throw new Exception("Loan request already reviewed.");

        loan.Status = review.Approve ? LoanStatus.Approved : LoanStatus.Rejected;
        loan.AdminNote = review.AdminNote;
        loan.ReviewedAt = DateTime.UtcNow;

        if (review.Approve)
        {
            loan.User.Balance += loan.Amount;
        }

        await repo.SaveChangesAsync();
    }
}
