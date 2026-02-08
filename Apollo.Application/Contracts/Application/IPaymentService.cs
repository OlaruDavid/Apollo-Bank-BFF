using ApolloBank.Domain.Requests;
using ApolloBank.Domain.Responses;

namespace Apollo.Application.Contracts.Application;

public interface IPaymentService
{
    Task SendPayment(Guid senderId, SendPaymentRequest request);
    Task<(List<PaymentResponse> Payments, int TotalCount)> GetUserPaymentsAsync(Guid userId, int page, int pageSize);
    Task<PaymentResponse?> GetPaymentByIdAsync(Guid userId, Guid paymentId);

}
