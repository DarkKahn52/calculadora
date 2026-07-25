/*Autor: Pablo Fecha: 25/07/2026*/
using System.Net.Http.Json;
using CalculadoraUnimex.Api.Models;
using CalculadoraUnimex.Api.Models.Pexels;

namespace CalculadoraUnimex.Api.Services;

public sealed class PexelsService : IPexelsService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PexelsService> _logger;

    public PexelsService(
        HttpClient httpClient,
        ILogger<PexelsService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<CarResponse> GetRandomCarAsync(
    CancellationToken cancellationToken = default)
{
    try
    {
        int randomPage = Random.Shared.Next(1, 21);

        string endpoint =
            $"search?query=car&orientation=landscape&size=medium&per_page=15&page={randomPage}";

        using HttpResponseMessage response =
            await _httpClient.GetAsync(endpoint, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string error =
                await response.Content.ReadAsStringAsync(cancellationToken);

            _logger.LogError(
                "Pexels respondió con {StatusCode}. Respuesta: {Respuesta}",
                (int)response.StatusCode,
                error);

            return new CarResponse(
                false,
                $"Pexels devolvió el código {(int)response.StatusCode}",
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty);
        }

        PexelsSearchResponse? result =
            await response.Content.ReadFromJsonAsync<PexelsSearchResponse>(
                cancellationToken: cancellationToken);

        if (result?.Photos is null || result.Photos.Count == 0)
        {
            return new CarResponse(
                false,
                "No se encontraron imágenes.",
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty);
        }

        PexelsPhoto photo =
            result.Photos[Random.Shared.Next(result.Photos.Count)];

        string imageUrl =
            string.IsNullOrWhiteSpace(photo.Src.Large)
                ? photo.Src.Original
                : photo.Src.Large;

        return new CarResponse(
            true,
            "Imagen obtenida correctamente.",
            imageUrl,
            photo.Photographer,
            photo.PhotographerUrl,
            photo.Url,
            string.IsNullOrWhiteSpace(photo.Alt)
                ? "Automóvil"
                : photo.Alt);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error al consultar Pexels.");

        return new CarResponse(
            false,
            ex.Message,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty);
    }
}
}