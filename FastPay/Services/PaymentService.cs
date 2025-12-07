using FastPay.Models;

namespace FastPay.Services
{
    public class PaymentService
    {
        private readonly IPaymentGateway _fastPay;
        private readonly IPaymentGateway _securePay;
        private int _transactionIdCounter = 1;

        // Injeção de dependência via construtor
        public PaymentService(FastPayGatewayAdapter fastPay, SecurePayGatewayAdapter securePay)
        {
            _fastPay = fastPay;
            _securePay = securePay;
        }

        public async Task<PaymentResponse> ProcessTransaction(PaymentRequest request)
        {
            IPaymentGateway preferredGateway;
            IPaymentGateway fallbackGateway;

            // Seleciona o provedor principal e o provedor de contingência
            if (request.Amount < 100.00m)
            {
                preferredGateway = _fastPay;
                fallbackGateway = _securePay;
            }
            else
            {
                preferredGateway = _securePay;
                fallbackGateway = _fastPay;
            }

            try
            {
                // Consome o provedor principal
                var response = await preferredGateway.ProcessPayment(request);
                response.Id = _transactionIdCounter++;
                return response;
            }
            catch (ProviderUnavailableException ex)
            {
                Console.WriteLine(ex.Message + $" Tentando fallback para {fallbackGateway.ProviderName}.");
                // Em caso de erro, consome o provedor de contigência
                var response = await fallbackGateway.ProcessPayment(request);
                response.Id = _transactionIdCounter++;
                return response;
            }
        }
    }
}