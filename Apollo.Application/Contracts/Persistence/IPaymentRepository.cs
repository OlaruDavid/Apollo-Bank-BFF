using ApolloBank.Domain.Entities;

namespace Apollo.Application.Contracts.Persistence;

public interface IPaymentRepository
{
    Task<User?> GetReceiver(string? phoneNumber, string? iban);
    Task<User?> GetUserById(Guid userId);
    Task AddPaymentAsync(Payment payment);
    Task SaveChangesAsync();
    Task<List<Payment>> GetUserPayments(Guid userId, int page, int pageSize);
    Task<int> GetUserPaymentsCount(Guid userId);
    Task<Payment?> GetById(Guid paymentId, Guid userId);
    Task<Payment?> GetPaymentWithUsers(Guid id);
    Task<bool> IsPaymentAlreadyReversed(Guid id);
    void Add(Payment payment);
}
