using FastPay.Models;
using Microsoft.AspNetCore.Mvc;
using FastPay.Services;
using System.Threading.Tasks;

namespace FastPay.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Define a rota como /api/payments

    public class PaymentsController : ControllerBase
    {
        private readonly PaymentService _paymentService;

        public PaymentsController(PaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<ActionResult<PaymentResponse>> ProcessPayment([FromBody] PaymentRequest request)
        {
            if (request.Amount <= 0)
            {
                return BadRequest("O valor deve ser positivo.");
            }

            try
            {
                // Consome o serviço que irá selecionar o provedor de pagamentos
                var response = await _paymentService.ProcessTransaction(request);
                return Ok(response);
            }
            catch (ProviderUnavailableException ex)
            {
                // Retorna um erro 503 Service Unavailable se ocorrer erro em ambos os provedores
                return StatusCode(503, new { status = "failed", message = ex.Message });
            }
        }
    }
}
