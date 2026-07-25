/*Autor: Pablo Fecha: 25/07/2026*/
using System.Data;
using CalculadoraUnimex.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CalculadoraUnimex.Api.Controllers;

[ApiController]
[Route("api/calificaciones")]
public sealed class CalificacionesController : ControllerBase
{
    private readonly IConfiguration _config;

    public CalificacionesController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet("{correo}")]
    public async Task<ActionResult<List<CalificacionDto>>> Cargar(string correo)
    {
        if (string.IsNullOrWhiteSpace(correo))
        {
            return BadRequest(new ApiResult(false, "El correo es obligatorio."));
        }

        var calificaciones = new List<CalificacionDto>();

        try
        {
            await using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await con.OpenAsync();
            await AsegurarTablaAsync(con);

            const string query = @"
                SELECT NombreAlumno, Carrera, Materia, PromedioParciales,
                       NecesitaExamen, CalificacionExamen, CalificacionFinal, Mensaje
                FROM Calificaciones
                WHERE CorreoUsuario = @Correo
                ORDER BY Id ASC";

            await using var cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 150).Value = correo.Trim();

            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                calificaciones.Add(new CalificacionDto
                {
                    NombreAlumno = reader["NombreAlumno"] as string,
                    Carrera = reader["Carrera"] as string,
                    Materia = reader["Materia"] as string,
                    PromedioParciales = reader["PromedioParciales"] == DBNull.Value ? null : Convert.ToDecimal(reader["PromedioParciales"]),
                    NecesitaExamen = reader["NecesitaExamen"] == DBNull.Value ? null : Convert.ToDecimal(reader["NecesitaExamen"]),
                    CalificacionExamen = reader["CalificacionExamen"] == DBNull.Value ? null : Convert.ToDecimal(reader["CalificacionExamen"]),
                    CalificacionFinal = reader["CalificacionFinal"] == DBNull.Value ? null : Convert.ToDecimal(reader["CalificacionFinal"]),
                    Mensaje = reader["Mensaje"] as string
                });
            }

            return Ok(calificaciones);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new ApiResult(false, "Error al cargar calificaciones: " + ex.Message));
        }
    }

    [HttpPost]
    public async Task<ActionResult> Guardar([FromBody] GuardarCalificacionesRequest request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Correo))
        {
            return BadRequest(new ApiResult(false, "El correo es obligatorio."));
        }

        List<CalificacionDto> calificaciones = request.Calificaciones ?? [];

        try
        {
            await using var con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await con.OpenAsync();
            await AsegurarTablaAsync(con);

            await using SqlTransaction transaccion = con.BeginTransaction();

            try
            {
                const string eliminar = "DELETE FROM Calificaciones WHERE CorreoUsuario = @Correo";

                await using (var cmdEliminar = new SqlCommand(eliminar, con, transaccion))
                {
                    cmdEliminar.Parameters.Add("@Correo", SqlDbType.NVarChar, 150).Value = request.Correo.Trim();
                    await cmdEliminar.ExecuteNonQueryAsync();
                }

                const string insertar = @"
                    INSERT INTO Calificaciones
                    (CorreoUsuario, NombreAlumno, Carrera, Materia, PromedioParciales,
                     NecesitaExamen, CalificacionExamen, CalificacionFinal, Mensaje)
                    VALUES
                    (@Correo, @NombreAlumno, @Carrera, @Materia, @PromedioParciales,
                     @NecesitaExamen, @CalificacionExamen, @CalificacionFinal, @Mensaje)";

                foreach (CalificacionDto c in calificaciones)
                {
                    await using var cmd = new SqlCommand(insertar, con, transaccion);
                    cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 150).Value = request.Correo.Trim();
                    cmd.Parameters.Add("@NombreAlumno", SqlDbType.NVarChar, 150).Value = (object?)c.NombreAlumno ?? DBNull.Value;
                    cmd.Parameters.Add("@Carrera", SqlDbType.NVarChar, 100).Value = (object?)c.Carrera ?? DBNull.Value;
                    cmd.Parameters.Add("@Materia", SqlDbType.NVarChar, 100).Value = (object?)c.Materia ?? DBNull.Value;
                    cmd.Parameters.Add("@PromedioParciales", SqlDbType.Decimal).Value = (object?)c.PromedioParciales ?? DBNull.Value;
                    cmd.Parameters.Add("@NecesitaExamen", SqlDbType.Decimal).Value = (object?)c.NecesitaExamen ?? DBNull.Value;
                    cmd.Parameters.Add("@CalificacionExamen", SqlDbType.Decimal).Value = (object?)c.CalificacionExamen ?? DBNull.Value;
                    cmd.Parameters.Add("@CalificacionFinal", SqlDbType.Decimal).Value = (object?)c.CalificacionFinal ?? DBNull.Value;
                    cmd.Parameters.Add("@Mensaje", SqlDbType.NVarChar, 300).Value = (object?)c.Mensaje ?? DBNull.Value;

                    await cmd.ExecuteNonQueryAsync();
                }

                await transaccion.CommitAsync();
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }

            return Ok(new GuardarCalificacionesResponse("Calificaciones guardadas correctamente", calificaciones.Count));
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new ApiResult(false, "Error al guardar calificaciones: " + ex.Message));
        }
    }

    private static async Task AsegurarTablaAsync(SqlConnection con)
    {
        const string sql = @"
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Calificaciones' AND xtype='U')
BEGIN
    CREATE TABLE Calificaciones (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CorreoUsuario NVARCHAR(150) NOT NULL,
        NombreAlumno NVARCHAR(150) NULL,
        Carrera NVARCHAR(100) NULL,
        Materia NVARCHAR(100) NULL,
        PromedioParciales DECIMAL(5,2) NULL,
        NecesitaExamen DECIMAL(5,2) NULL,
        CalificacionExamen DECIMAL(5,2) NULL,
        CalificacionFinal DECIMAL(5,2) NULL,
        Mensaje NVARCHAR(300) NULL,
        FechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
    );
END";

        await using var cmd = new SqlCommand(sql, con);
        await cmd.ExecuteNonQueryAsync();
    }
}
