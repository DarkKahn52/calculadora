using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LoginMvcMariaDb.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            string? correo = HttpContext.Session.GetString("UsuarioCorreo");

            if (string.IsNullOrEmpty(correo))
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.CorreoUsuario = correo;
            return View();
        }

        [HttpGet]
        public IActionResult CargarCalificaciones()
        {
            string? correo = HttpContext.Session.GetString("UsuarioCorreo");

            if (string.IsNullOrEmpty(correo))
            {
                return Unauthorized(new { mensaje = "No hay sesión activa" });
            }

            List<CalificacionDto> calificaciones = new List<CalificacionDto>();

            try
            {
                string conexion = _configuration.GetConnectionString("DefaultConnection")!;

                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();
                    AsegurarTablaCalificaciones(con);

                    string query = @"
                        SELECT 
                            NombreAlumno,
                            Carrera,
                            Materia,
                            PromedioParciales,
                            NecesitaExamen,
                            CalificacionExamen,
                            CalificacionFinal,
                            Mensaje
                        FROM Calificaciones
                        WHERE CorreoUsuario = @CorreoUsuario
                        ORDER BY Id ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CorreoUsuario", correo);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                calificaciones.Add(new CalificacionDto
                                {
                                    NombreAlumno = reader["NombreAlumno"] == DBNull.Value ? "" : reader["NombreAlumno"].ToString(),
                                    Carrera = reader["Carrera"] == DBNull.Value ? "" : reader["Carrera"].ToString(),
                                    Materia = reader["Materia"] == DBNull.Value ? "" : reader["Materia"].ToString(),
                                    PromedioParciales = reader["PromedioParciales"] == DBNull.Value ? null : Convert.ToDecimal(reader["PromedioParciales"]),
                                    NecesitaExamen = reader["NecesitaExamen"] == DBNull.Value ? null : Convert.ToDecimal(reader["NecesitaExamen"]),
                                    CalificacionExamen = reader["CalificacionExamen"] == DBNull.Value ? null : Convert.ToDecimal(reader["CalificacionExamen"]),
                                    CalificacionFinal = reader["CalificacionFinal"] == DBNull.Value ? null : Convert.ToDecimal(reader["CalificacionFinal"]),
                                    Mensaje = reader["Mensaje"] == DBNull.Value ? "" : reader["Mensaje"].ToString()
                                });
                            }
                        }
                    }
                }

                return Json(calificaciones);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = "Error al cargar calificaciones: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult GuardarCalificaciones([FromBody] List<CalificacionDto>? calificaciones)
        {
            string? correo = HttpContext.Session.GetString("UsuarioCorreo");

            if (string.IsNullOrEmpty(correo))
            {
                return Unauthorized(new { mensaje = "No hay sesión activa. Inicia sesión nuevamente." });
            }

            calificaciones ??= new List<CalificacionDto>();

            try
            {
                string conexion = _configuration.GetConnectionString("DefaultConnection")!;

                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();
                    AsegurarTablaCalificaciones(con);

                    using (SqlTransaction transaccion = con.BeginTransaction())
                    {
                        try
                        {
                            string eliminar = "DELETE FROM Calificaciones WHERE CorreoUsuario = @CorreoUsuario";

                            using (SqlCommand cmdEliminar = new SqlCommand(eliminar, con, transaccion))
                            {
                                cmdEliminar.Parameters.AddWithValue("@CorreoUsuario", correo);
                                cmdEliminar.ExecuteNonQuery();
                            }

                            string insertar = @"
                                INSERT INTO Calificaciones
                                (
                                    CorreoUsuario,
                                    NombreAlumno,
                                    Carrera,
                                    Materia,
                                    PromedioParciales,
                                    NecesitaExamen,
                                    CalificacionExamen,
                                    CalificacionFinal,
                                    Mensaje
                                )
                                VALUES
                                (
                                    @CorreoUsuario,
                                    @NombreAlumno,
                                    @Carrera,
                                    @Materia,
                                    @PromedioParciales,
                                    @NecesitaExamen,
                                    @CalificacionExamen,
                                    @CalificacionFinal,
                                    @Mensaje
                                )";

                            foreach (var c in calificaciones)
                            {
                                using (SqlCommand cmd = new SqlCommand(insertar, con, transaccion))
                                {
                                    cmd.Parameters.AddWithValue("@CorreoUsuario", correo);
                                    cmd.Parameters.AddWithValue("@NombreAlumno", (object?)c.NombreAlumno ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Carrera", (object?)c.Carrera ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Materia", (object?)c.Materia ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@PromedioParciales", (object?)c.PromedioParciales ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@NecesitaExamen", (object?)c.NecesitaExamen ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@CalificacionExamen", (object?)c.CalificacionExamen ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@CalificacionFinal", (object?)c.CalificacionFinal ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Mensaje", (object?)c.Mensaje ?? DBNull.Value);

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaccion.Commit();
                        }
                        catch
                        {
                            transaccion.Rollback();
                            throw;
                        }
                    }
                }

                return Json(new { mensaje = "Calificaciones guardadas correctamente", total = calificaciones.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = "Error al guardar calificaciones: " + ex.Message });
            }
        }

        private static void AsegurarTablaCalificaciones(SqlConnection con)
        {
            string sql = @"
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
END;

IF COL_LENGTH('Calificaciones','CorreoUsuario') IS NULL ALTER TABLE Calificaciones ADD CorreoUsuario NVARCHAR(150) NULL;
IF COL_LENGTH('Calificaciones','NombreAlumno') IS NULL ALTER TABLE Calificaciones ADD NombreAlumno NVARCHAR(150) NULL;
IF COL_LENGTH('Calificaciones','Carrera') IS NULL ALTER TABLE Calificaciones ADD Carrera NVARCHAR(100) NULL;
IF COL_LENGTH('Calificaciones','Materia') IS NULL ALTER TABLE Calificaciones ADD Materia NVARCHAR(100) NULL;
IF COL_LENGTH('Calificaciones','PromedioParciales') IS NULL ALTER TABLE Calificaciones ADD PromedioParciales DECIMAL(5,2) NULL;
IF COL_LENGTH('Calificaciones','NecesitaExamen') IS NULL ALTER TABLE Calificaciones ADD NecesitaExamen DECIMAL(5,2) NULL;
IF COL_LENGTH('Calificaciones','CalificacionExamen') IS NULL ALTER TABLE Calificaciones ADD CalificacionExamen DECIMAL(5,2) NULL;
IF COL_LENGTH('Calificaciones','CalificacionFinal') IS NULL ALTER TABLE Calificaciones ADD CalificacionFinal DECIMAL(5,2) NULL;
IF COL_LENGTH('Calificaciones','Mensaje') IS NULL ALTER TABLE Calificaciones ADD Mensaje NVARCHAR(300) NULL;
IF COL_LENGTH('Calificaciones','FechaRegistro') IS NULL ALTER TABLE Calificaciones ADD FechaRegistro DATETIME NULL DEFAULT GETDATE();
";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();
        }

        public class CalificacionDto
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
    }
}
