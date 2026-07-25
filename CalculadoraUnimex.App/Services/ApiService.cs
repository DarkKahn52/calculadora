/*Autor: Pablo Fecha: 25/07/2026*/
using System.Net.Http.Json;
using CalculadoraUnimex.App.Models;

namespace CalculadoraUnimex.App.Services;

public sealed class ApiService
{
    private readonly HttpClient _http;

    public ApiService()
    {
        var baseUrl = DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.134.29.55:51019/"
            : "http://localhost:5098/";

        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };
    }

    public Task<ApiResult> LoginAsync(LoginRequest request)
        => SendAsync("api/auth/login", request);

    public Task<ApiResult> RegisterAsync(RegisterRequest request)
        => SendAsync("api/auth/register", request);

    public async Task<CarResponse> GetRandomCarAsync()
    {
        using HttpResponseMessage response =
            await _http.GetAsync("api/car/random");

        CarResponse? result =
            await response.Content.ReadFromJsonAsync<CarResponse>();

        if (result is not null)
        {
            return result;
        }

        throw new InvalidOperationException(
            $"El servidor devolvió una respuesta no válida ({(int)response.StatusCode}).");
    }

    public async Task<List<CalificacionDto>> GetCalificacionesAsync(string correo)
    {
        using HttpResponseMessage response =
            await _http.GetAsync($"api/calificaciones/{Uri.EscapeDataString(correo)}");

        if (!response.IsSuccessStatusCode)
        {
            return [];
        }

        List<CalificacionDto>? result =
            await response.Content.ReadFromJsonAsync<List<CalificacionDto>>();

        return result ?? [];
    }

    public async Task<(bool Success, string Message)> GuardarCalificacionesAsync(GuardarCalificacionesRequest request)
    {
        using HttpResponseMessage response =
            await _http.PostAsJsonAsync("api/calificaciones", request);

        if (response.IsSuccessStatusCode)
        {
            GuardarCalificacionesResponse? ok =
                await response.Content.ReadFromJsonAsync<GuardarCalificacionesResponse>();

            return (true, ok?.Mensaje ?? "Calificaciones guardadas correctamente");
        }

        ApiResult? error = null;

        try
        {
            error = await response.Content.ReadFromJsonAsync<ApiResult>();
        }
        catch
        {
            // El cuerpo del error no tenia el formato esperado; se usa un mensaje generico.
        }

        return (false, error?.Message ?? $"No se pudieron guardar las calificaciones ({(int)response.StatusCode}).");
    }

    private async Task<ApiResult> SendAsync<T>(string path, T body)
    {
        using HttpResponseMessage response =
            await _http.PostAsJsonAsync(path, body);

        ApiResult? result =
            await response.Content.ReadFromJsonAsync<ApiResult>();

        return result ?? new ApiResult(
            false,
            $"El servidor devolvió una respuesta no válida ({(int)response.StatusCode}).");
    }
}
