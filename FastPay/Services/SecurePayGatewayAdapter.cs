using FastPay.Models;

namespace FastPay.Services
{
    public class SecurePayGatewayAdapter : IPaymentGateway
    {
        public string ProviderName => "SecurePay";
        private const decimal FEE_RATE = 0.0299m; // 2.99%
        private const decimal FIXED_FEE = 0.40m;

        public async Task<PaymentResponse> ProcessPayment(PaymentRequest request)
        {
            Console.WriteLine($"Chamando SecurePay para R${request.Amount}...");
            // Simula chamada de API externa da SecurePay
            var amountCents = (int)(request.Amount * 100);
            await Task.Delay(100);

            // Simulaa de resposta da SecurePay
            var apiResponse = new { transaction_id = "SP-19283", result = "success" };

            if (apiResponse.result == "success")
            {
                decimal fee = (request.Amount * FEE_RATE) + FIXED_FEE;
                decimal netAmount = request.Amount - fee;

                return new PaymentResponse
                {
                    ExternalId = apiResponse.transaction_id,
                    Status = "approved",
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