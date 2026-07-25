/*Autor: Pablo Fecha: 25/07/2026*/
using CalculadoraUnimex.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

string pexelsApiKey =
    builder.Configuration["Pexels:ApiKey"]
    ?? throw new InvalidOperationException(
        "No se configuró la API Key de Pexels.");

string pexelsBaseUrl =
    builder.Configuration["Pexels:BaseUrl"]
    ?? "https://api.pexels.com/v1/";

builder.Services.AddHttpClient<IPexelsService, PexelsService>(client =>
{
    client.BaseAddress = new Uri(pexelsBaseUrl);

    client.Timeout = TimeSpan.FromSeconds(30);

    client.DefaultRequestHeaders.Clear();

    client.DefaultRequestHeaders.Add(
        "Authorization",
        pexelsApiKey.Trim());

    client.DefaultRequestHeaders.Add(
        "Accept",
        "application/json");
});

var app = builder.Build();

app.UseCors();

app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    servicio = "Calculadora UNIMEX API",
    estado = "activo"
}));

app.Run();