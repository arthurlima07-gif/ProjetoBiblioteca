using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaMVC.Data;
using BibliotecaMVC.Models;

namespace BibliotecaMVC.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _db;

        public UsuariosController(AppDbContext db)
        {
            _db = db;
        }

        private bool EstaLogado()
        {
            return HttpContext.Session.GetInt32("UsuarioId") != null;
        }

        private bool EhAdministrador()
        {
            return HttpContext.Session.GetString("EhAdministrador") == "True";
        }

        public async Task<IActionResult> Index()
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
            {
                TempData["Erro"] = "Apenas administradores possuem acesso.";
                return RedirectToAction("Index", "Home");
            }

            return View(await _db.Usuarios.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            var usuario = await _db.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        public IActionResult Create()
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            if (await _db.Usuarios.AnyAsync(x => x.Email == usuario.Email))
            {
                ModelState.AddModelError("Email", "E-mail já cadastrado.");
            }

            usuario.DataNascimento =
                DateTime.SpecifyKind(
                    usuario.DataNascimento,
                    DateTimeKind.Utc
                );

            if (!ModelState.IsValid)
                return View(usuario);

            _db.Usuarios.Add(usuario);

            await _db.SaveChangesAsync();

            TempData["Sucesso"] = "Usuário cadastrado com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            var usuario = await _db.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            if (id != usuario.Id)
                return NotFound();

            usuario.DataNascimento =
                DateTime.SpecifyKind(
                    usuario.DataNascimento,
                    DateTimeKind.Utc
                );

            if (!ModelState.IsValid)
                return View(usuario);

            _db.Update(usuario);

            await _db.SaveChangesAsync();

            TempData["Sucesso"] = "Usuário atualizado com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            var usuario = await _db.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            var usuario = await _db.Usuarios.FindAsync(id);

            if (usuario != null)
            {
                _db.Usuarios.Remove(usuario);
                await _db.SaveChangesAsync();
            }

            TempData["Sucesso"] = "Usuário removido com sucesso.";

            return RedirectToAction(nameof(Index));
        }
    }
}