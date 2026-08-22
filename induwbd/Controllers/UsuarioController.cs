using induwbd.Models;
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web.Mvc;

namespace induwbd.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IndukitchenContext db = new IndukitchenContext();

        // GET: Usuario/Registro
        public ActionResult Registro()
        {
            return View();
        }

        // POST: Usuario/Registro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registro([Bind(Include = "Email,Password")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                if (db.Usuarios.Any(u => u.Email == usuario.Email))
                {
                    ModelState.AddModelError("", "Ya existe una cuenta registrada con ese correo.");
                    return View(usuario);
                }

                usuario.RoleId = 1; // Rol por defecto: Cliente
                db.Usuarios.Add(usuario);
                db.SaveChanges();

                EnviarCorreoDeBienvenida(usuario.Email);

                return RedirectToAction("Login");
            }

            return View(usuario);
        }

        // GET: Usuario/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Usuario/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            var usuario = db.Usuarios.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (usuario != null)
            {
                Session["UserId"] = usuario.UserId;
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Correo o contraseña incorrectos.");
            return View();
        }

        // GET: Usuario/Logout
        public ActionResult Logout()
        {
            Session["UserId"] = null;
            return RedirectToAction("Login");
        }

        // GET: Usuario/Perfil
        public ActionResult Perfil()
        {
            int userId = (int)Session["UserId"];
            var usuario = db.Usuarios.Find(userId);
            if (usuario == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }
            return View(usuario);
        }

        // POST: Usuario/Perfil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Perfil([Bind(Include = "UserId,Email,Password")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                var existingUser = db.Usuarios.Find(usuario.UserId);
                if (existingUser != null)
                {
                    existingUser.Email = usuario.Email;
                    existingUser.Password = usuario.Password;
                    db.SaveChanges();
                }
                return RedirectToAction("Perfil");
            }
            return View(usuario);
        }

        private void EnviarCorreoDeBienvenida(string email)
        {
            // Credenciales del correo de INDUKITCHEN.
            // Se leen desde Web.config (appSettings) en lugar de estar
            // escritas en el código, para no exponerlas en el repositorio.
            string correoIndukitchen = ConfigurationManager.AppSettings["IndukitchenEmail"];
            string contraseñaIndukitchen = ConfigurationManager.AppSettings["IndukitchenEmailPassword"];

            if (string.IsNullOrEmpty(correoIndukitchen) || string.IsNullOrEmpty(contraseñaIndukitchen))
            {
                Console.WriteLine("Credenciales de correo no configuradas en Web.config.");
                return;
            }

            // Crear un mensaje de correo
            MailMessage mensaje = new MailMessage();
            mensaje.From = new MailAddress(correoIndukitchen);
            mensaje.To.Add(email);
            mensaje.Subject = "¡Bienvenido a INDUKITCHEN!";
            mensaje.Body = "¡Hola! Gracias por registrarte en INDUKITCHEN. Esperamos que disfrutes de nuestros productos y servicios.";

            // Configurar el servidor SMTP
            SmtpClient clienteSmtp = new SmtpClient("smtp.gmail.com", 587);
            clienteSmtp.EnableSsl = true;
            clienteSmtp.UseDefaultCredentials = false;
            clienteSmtp.Credentials = new System.Net.NetworkCredential(correoIndukitchen, contraseñaIndukitchen);

            // Enviar el correo
            try
            {
                clienteSmtp.Send(mensaje);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al enviar el correo: " + ex.Message);
            }
            finally
            {
                // Liberar recursos
                mensaje.Dispose();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
