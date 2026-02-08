using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApolloBank.Persistence.Repositories;

public class PaymentRepository(ApolloBankContext context) : IPaymentRepository
{
    public async Task<User?> GetReceiver(string? phoneNumber, string? iban)
    => await context.Users.FirstOrDefaultAsync(u =>
            (!string.IsNullOrWhiteSpace(phoneNumber) && u.PhoneNumber == phoneNumber) ||
            (!string.IsNullOrWhiteSpace(iban) && u.IBAN == iban)
    );
    
    public async Task<User?> GetUserById(Guid userId)
    => await context.Users.FirstOrDefaultAsync(u => u.Id == userId);

    public async Task AddPaymentAsync(Payment payment)
    => context.Payments.Add(payment);

    public async Task SaveChangesAsync()
    => await context.SaveChangesAsync();

    public async Task<List<Payment>> GetUserPayments(Guid userId, int page, int pageSize)
    => await context.Payments
            .AsNoTracking()
            .Include(p => p.Sender)
            .Include(p => p.Receiver)
            .Where(p => p.SenderId == userId || p.ReceiverId == userId)
            .OrderByDescending(p => p.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<int> GetUserPaymentsCount(Guid userId)
    => await context.Payments
            .Where(p => p.SenderId == userId || p.ReceiverId == userId)
            .CountAsync();

    public async Task<Payment?> GetById(Guid paymentId, Guid userId)
    => await context.Payments
            .Include(p => p.Sender)
            .Include(p => p.Receiver)
            .FirstOrDefaultAsync(p =>
                p.Id == paymentId &&
                (p.SenderId == userId || p.ReceiverId == userId)
            );

    public async Task<Payment?> GetPaymentWithUsers(Guid id)
    => await context.Payments
            .Include(p => p.Sender)
            .Include(p => p.Receiver)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<bool> IsPaymentAlreadyReversed(Guid id)
    => await context.Payments.AnyAsync(p => p.ReversedPaymentId == id);

    public void Add(Payment payment)
    => context.Payments.Add(payment);
}
