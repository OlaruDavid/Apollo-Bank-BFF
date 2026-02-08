using Apollo.Application.Contracts.Application;
using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Entities;

namespace Apollo.Application.Implementations;

public class PaymentReversalService(IPaymentRepository repo) : IPaymentReversalService
{
    public async Task ReversePayment(Guid paymentId)
    {
        var original = await repo.GetPaymentWithUsers(paymentId) ?? throw new Exception("Original payment not found.");

        if (await repo.IsPaymentAlreadyReversed(paymentId))
            throw new Exception("Payment has already been reversed.");

        original.Receiver.Balance -= original.Amount;
        original.Sender.Balance += original.Amount;

        var reversal = new Payment
        {
            Id = Guid.NewGuid(),
            SenderId = original.ReceiverId,
            ReceiverId = original.SenderId,
            Amount = original.Amount,
            Timestamp = DateTime.UtcNow,
            Description = $"[REVERSAL] of {original.Id} (receiver overdraft: {original.Receiver.Balance < 0})",
            ReversedPaymentId = paymentId
        };

        repo.Add(reversal);
        await repo.SaveChangesAsync();
    }
}
