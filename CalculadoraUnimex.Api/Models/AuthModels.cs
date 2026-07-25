/*Autor: Pablo Fecha: 25/07/2026*/
namespace CalculadoraUnimex.Api.Models;public sealed record LoginRequest(string Correo,string Password);public sealed record RegisterRequest(string Nombre,string Correo,string Password,string ConfirmarPassword);public sealed record ApiResult(bool Success,string Message);
