/*Autor: Pablo Fecha: 25/07/2026*/
namespace CalculadoraUnimex.Api.Models;

public sealed record CarResponse(
    bool Success,
    string Message,
    string ImageUrl,
    string Photographer,
    string PhotographerUrl,
    string PexelsUrl,
    string Description
);