using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LoginMvcMariaDb.Controllers
{
    public class AuthController : Controller
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UsuarioCorreo") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(string correo, string password)
        {
            try
            {
                string conexion = _configuration.GetConnectionString("DefaultConnection")!;

                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();

                    string query = "SELECT COUNT(*) FROM Usuarios WHERE Correo = @Correo AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Correo", correo);
                        cmd.Parameters.AddWithValue("@Password", password);

                        int existe = (int)cmd.ExecuteScalar();

                        if (existe > 0)
                        {
                            HttpContext.Session.SetString("UsuarioCorreo", correo);
                            return RedirectToAction("Index", "Home");
                        }
                    }
                }

                ViewBag.Error = "Correo o contraseña incorrectos";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al iniciar sesión: " + ex.Message;
                return View();
            }
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registro(string nombre, string correo, string password, string confirmarPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombre) ||
                    string.IsNullOrWhiteSpace(correo) ||
                    string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(confirmarPassword))
                {
                    ViewBag.Error = "Todos los campos son obligatorios";
                    return View();
                }

                if (password != confirmarPassword)
                {
                    ViewBag.Error = "Las contraseñas no coinciden";
                    return View();
                }

                string conexion = _configuration.GetConnectionString("DefaultConnection")!;

                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();

                    string revisar = "SELECT COUNT(*) FROM Usuarios WHERE Correo = @Correo";

                    using (SqlCommand cmdRevisar = new SqlCommand(revisar, con))
                    {
                        cmdRevisar.Parameters.AddWithValue("@Correo", correo);

                        int existe = (int)cmdRevisar.ExecuteScalar();

                        if (existe > 0)
                        {
                            ViewBag.Error = "Ese correo ya está registrado";
                            return View();
                        }
                    }

                    string insertar = @"INSERT INTO Usuarios (Nombre, Correo, Password)
                                        VALUES (@Nombre, @Correo, @Password)";

                    using (SqlCommand cmd = new SqlCommand(insertar, con))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", nombre);
                        cmd.Parameters.AddWithValue("@Correo", correo);
                        cmd.Parameters.AddWithValue("@Password", password);

                        cmd.ExecuteNonQuery();
                    }
                }

                TempData["Mensaje"] = "Registro exitoso. Ya puedes iniciar sesión.";
                return RedirectToAction("Login", "Auth");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al registrar usuario: " + ex.Message;
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}
