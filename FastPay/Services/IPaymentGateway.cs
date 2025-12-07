using FastPay.Models;

namespace FastPay.Services
{
    public interface IPaymentGateway
    {
        string ProviderName { get; }
        Task<PaymentResponse> ProcessPayment(PaymentRequest request);
    }
}