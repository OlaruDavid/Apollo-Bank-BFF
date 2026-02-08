using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApolloBank.Persistence.Repositories;

public class LoanRepository(ApolloBankContext context) : ILoanRepository
{
    public async Task AddAsync(LoanRequest loan)
    => context.LoanRequests.Add(loan);

    public async Task<List<LoanRequest>> GetByUser(Guid userId)
    => await context.LoanRequests
            .AsNoTracking()
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.RequestedAt)
            .ToListAsync();

    public async Task<LoanRequest?> GetById(Guid userId, Guid loanId)
    => await context.LoanRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == loanId && l.UserId == userId);

    public async Task SaveChangesAsync()
    => await context.SaveChangesAsync();

    public async Task<List<LoanRequest>> GetAll()
    => await context.LoanRequests
        .Include(l => l.User) 
        .OrderByDescending(l => l.RequestedAt)
        .ToListAsync();

    public async Task<LoanRequest?> GetById(Guid loanId)
    => await context.LoanRequests
        .Include(l => l.User)
        .FirstOrDefaultAsync(l => l.Id == loanId);
}
