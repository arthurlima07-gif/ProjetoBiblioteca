using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaMVC.Data;

namespace BibliotecaMVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        // Tela de Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // Efetuar Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string senha)
        {
            var usuario = await _db.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.Email == email &&
                    u.Senha == senha &&
                    u.Ativo);

            if (usuario == null)
            {
                ViewBag.Erro = "E-mail ou senha inválidos.";
                return View();
            }

            // Salva dados do usuário na sessão
            HttpContext.Session.SetInt32(
                "UsuarioId",
                usuario.Id
            );

            HttpContext.Session.SetString(
                "UsuarioNome",
                usuario.NomeCompleto
            );

            // NOVO
            HttpContext.Session.SetString(
                "EhAdministrador",
                usuario.EhAdministrador.ToString()
            );

            return RedirectToAction("Index", "Home");
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}