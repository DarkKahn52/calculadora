/*Autor: Pablo Fecha: 25/07/2026*/
using CalculadoraUnimex.Api.Models;

namespace CalculadoraUnimex.Api.Services;

public interface IPexelsService
{
    Task<CarResponse> GetRandomCarAsync(
        CancellationToken cancellationToken = default);
}