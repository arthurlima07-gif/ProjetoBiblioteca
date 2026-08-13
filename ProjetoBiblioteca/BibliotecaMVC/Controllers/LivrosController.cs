using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaMVC.Data;
using BibliotecaMVC.Models;

namespace BibliotecaMVC.Controllers
{
    public class LivrosController : Controller
    {
        private readonly AppDbContext _db;

        public LivrosController(AppDbContext db)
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

            return View(await _db.Livros.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            var livro = await _db.Livros.FindAsync(id);

            if (livro == null)
                return NotFound();

            return View(livro);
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
        public async Task<IActionResult> Create(Livro livro)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
                return View(livro);

            _db.Livros.Add(livro);

            await _db.SaveChangesAsync();

            TempData["Sucesso"] = "Livro cadastrado com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            var livro = await _db.Livros.FindAsync(id);

            if (livro == null)
                return NotFound();

            return View(livro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Livro livro)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            if (id != livro.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(livro);

            _db.Update(livro);

            await _db.SaveChangesAsync();

            TempData["Sucesso"] = "Livro atualizado com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            var livro = await _db.Livros.FindAsync(id);

            if (livro == null)
                return NotFound();

            return View(livro);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (!EhAdministrador())
                return RedirectToAction("Index", "Home");

            var livro = await _db.Livros.FindAsync(id);

            if (livro != null)
            {
                _db.Livros.Remove(livro);

                await _db.SaveChangesAsync();
            }

            TempData["Sucesso"] = "Livro removido com sucesso.";

            return RedirectToAction(nameof(Index));
        }
    }
}