// Simula uma exceção de conexão para o fallback
using FastPay.Models;

namespace FastPay.Services
{
    public class ProviderUnavailableException : Exception
    {
        public ProviderUnavailableException(string providerName) : base($"{providerName} está indisponível.") { }
    }

    public class FastPayGatewayAdapter : IPaymentGateway
    {
        public string ProviderName => "FastPay";
        private const decimal FEE_RATE = 0.0349m; // 3.49%

        public async Task<PaymentResponse> ProcessPayment(PaymentRequest request)
        {
            Console.WriteLine($"Chamando FastPay para R${request.Amount}...");
            // Simula chamada de API do provedor
            await Task.Delay(100);

            // Simula de resposta do provedor FastPay
            var apiResponse = new { id = "FP-884512", status = "approved", status_detail = "Pagamento aprovado" };

            if (apiResponse.status == "approved")
            {
                decimal fee = request.Amount * FEE_RATE;
                decimal netAmount = request.Amount - fee;

                return new PaymentResponse
                {
                    ExternalId = apiResponse.id,
                    Status = apiResponse.status,
                    Provider = ProviderName,
                    GrossAmount = Math.Round(request.Amount, 2),
                    Fee = Math.Round(fee, 2),
                    NetAmount = Math.Round(netAmount, 2)
                };
            }

            throw new ProviderUnavailableException(ProviderName);
        }
    }
}