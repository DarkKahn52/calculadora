/*Autor: Pablo Fecha: 25/07/2026*/
using CalculadoraUnimex.Api.Models;
using CalculadoraUnimex.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraUnimex.Api.Controllers;

[ApiController]
[Route("api/car")]
public sealed class CarController : ControllerBase
{
    private readonly IPexelsService _pexelsService;

    public CarController(IPexelsService pexelsService)
    {
        _pexelsService = pexelsService;
    }

    [HttpGet("random")]
    public async Task<ActionResult<CarResponse>> GetRandomCar(
        CancellationToken cancellationToken)
    {
        CarResponse result =
            await _pexelsService.GetRandomCarAsync(cancellationToken);

        if (!result.Success)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                result);
        }

        return Ok(result);
    }
}