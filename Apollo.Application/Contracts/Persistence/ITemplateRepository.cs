using ApolloBank.Domain.Entities;

namespace Apollo.Application.Contracts.Persistence;

public interface ITemplateRepository
{
    Task<List<PaymentTemplate>> GetByUserAsync(Guid userId);
    Task<PaymentTemplate?> GetByIdAsync(Guid id, Guid userId);
    Task AddAsync(PaymentTemplate template);
    Task DeleteAsync(PaymentTemplate template);
    Task SaveChangesAsync();
}
