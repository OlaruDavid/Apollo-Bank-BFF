using Apollo.Application.Contracts.Application;
using Apollo.Application.Contracts.Persistence;
using ApolloBank.Domain.Entities;
using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Implementations;

public class PaymentService(IPaymentRepository repo) : IPaymentService
{
    public async Task SendPayment(Guid senderId, SendPaymentRequest request)
    {
        if (request.Amount <= 0)
            throw new Exception("Invalid amount.");

        var sender = await repo.GetUserById(senderId) ?? throw new Exception("Sender not found.");

        var receiver = await repo.GetReceiver(request.ToPhoneNumber, request.ToIban) ?? throw new Exception("Receiver not found.");

        if (sender.Id == receiver.Id)
            throw new Exception("Cannot send money to yourself.");

        if (sender.Balance < request.Amount)
            throw new Exception("Insufficient funds.");

        sender.Balance -= request.Amount;
        receiver.Balance += request.Amount;

        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            SenderId = sender.Id,
            ReceiverId = receiver.Id,
            Amount = request.Amount,
            Description = request.Description ?? string.Empty
        };

        await repo.AddPaymentAsync(payment);
        await repo.SaveChangesAsync();
    }

    public async Task<(List<PaymentResponse> Payments, int TotalCount)> GetUserPaymentsAsync(Guid userId, int page, int pageSize)
    {
        var payments = await repo.GetUserPayments(userId, page, pageSize);
        var total = await repo.GetUserPaymentsCount(userId);

        var result = payments.Select(p => new PaymentResponse
        {
            Id = p.Id,
            Amount = p.Amount,
            Description = p.Description,
            Timestamp = p.Timestamp,
            SenderUsername = p.Sender.Username,
            ReceiverUsername = p.Receiver.Username
        }).ToList();

        return (result, total);
    }

    public async Task<PaymentResponse?> GetPaymentByIdAsync(Guid userId, Guid paymentId)
    {
        var p = await repo.GetById(paymentId, userId);
        if (p == null) return null;

        return new PaymentResponse
        {
            Id = p.Id,
            Amount = p.Amount,
            Description = p.Description,
            Timestamp = p.Timestamp,
            SenderUsername = p.Sender.Username,
            ReceiverUsername = p.Receiver.Username
        };
    }
}
