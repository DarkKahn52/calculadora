/*Autor: Pablo Fecha: 25/07/2026*/
namespace CalculadoraUnimex.App.Models;

public sealed class CalificacionDto
{
    public string? NombreAlumno { get; set; }
    public string? Carrera { get; set; }
    public string? Materia { get; set; }
    public decimal? PromedioParciales { get; set; }
    public decimal? NecesitaExamen { get; set; }
    public decimal? CalificacionExamen { get; set; }
    public decimal? CalificacionFinal { get; set; }
    public string? Mensaje { get; set; }
}

public sealed class GuardarCalificacionesRequest
{
    public string Correo { get; set; } = string.Empty;
    public List<CalificacionDto> Calificaciones { get; set; } = [];
}

public sealed record GuardarCalificacionesResponse(string Mensaje, int Total);
