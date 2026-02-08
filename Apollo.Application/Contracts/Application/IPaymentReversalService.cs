namespace Apollo.Application.Contracts.Application;

public interface IPaymentReversalService
{
    Task ReversePayment(Guid paymentId);
}
