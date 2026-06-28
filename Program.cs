using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession();

var app = builder.Build();

CrearTablasSiNoExisten(app.Configuration);

app.UseStaticFiles();
app.UseRouting();

app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();

static void CrearTablasSiNoExisten(IConfiguration configuration)
{
    string conexion = configuration.GetConnectionString("DefaultConnection")!;

    using SqlConnection con = new SqlConnection(conexion);
    con.Open();

    string sql = @"
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Usuarios' AND xtype='U')
BEGIN
    CREATE TABLE Usuarios (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Correo NVARCHAR(150) NOT NULL UNIQUE,
        Password NVARCHAR(100) NOT NULL
    );
END;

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
";

    using SqlCommand cmd = new SqlCommand(sql, con);
    cmd.ExecuteNonQuery();
}
