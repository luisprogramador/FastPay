using FastPay.Services;

var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços ao container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- Registro dos Serviços de Pagamento no Container de DI ---
builder.Services.AddTransient<FastPayGatewayAdapter>();
builder.Services.AddTransient<SecurePayGatewayAdapter>();
builder.Services.AddTransient<PaymentService>();
// Note que não registramos IPaymentGateway, pois usamos as classes concretas 
// no PaymentService para a lógica de seleção e fallback.
// ------------------------------------------------------------------

var app = builder.Build();

// Configura o pipeline de requisição HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
