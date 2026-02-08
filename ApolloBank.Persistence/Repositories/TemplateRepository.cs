using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApolloBank.Persistence.Repositories;

public class TemplateRepository(ApolloBankContext context) : ITemplateRepository
{
    public async Task<List<PaymentTemplate>> GetByUserAsync(Guid userId)
    => await context.PaymentTemplates
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .ToListAsync();

    public async Task<PaymentTemplate?> GetByIdAsync(Guid id, Guid userId)
    => await context.PaymentTemplates.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

    public async Task AddAsync(PaymentTemplate template)
    => context.PaymentTemplates.Add(template);

    public async Task DeleteAsync(PaymentTemplate template)
    => context.PaymentTemplates.Remove(template);

    public async Task SaveChangesAsync()
    => await context.SaveChangesAsync();
    
}
