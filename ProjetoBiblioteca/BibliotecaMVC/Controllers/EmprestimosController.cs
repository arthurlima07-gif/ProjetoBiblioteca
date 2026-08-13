using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaMVC.Data;
using BibliotecaMVC.Models;

namespace BibliotecaMVC.Controllers
{
    public class EmprestimosController : Controller
    {
        private readonly AppDbContext _db;

        public EmprestimosController(AppDbContext db)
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

        // Livros disponíveis
        public async Task<IActionResult> Index()
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (EhAdministrador())
            {
                TempData["Erro"] =
                    "Administradores não realizam empréstimos.";

                return RedirectToAction(nameof(Historico));
            }

            var livros = await _db.Livros
                .Where(x => x.QuantidadeEstoque > 0)
                .ToListAsync();

            return View(livros);
        }

        // Registrar empréstimo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(int livroId)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (EhAdministrador())
            {
                TempData["Erro"] =
                    "Administradores não podem realizar empréstimos.";

                return RedirectToAction(nameof(Historico));
            }

            int usuarioId =
                HttpContext.Session.GetInt32("UsuarioId")!.Value;

            var usuario =
                await _db.Usuarios.FindAsync(usuarioId);

            var livro =
                await _db.Livros.FindAsync(livroId);

            if (usuario == null || livro == null)
            {
                TempData["Erro"] = "Dados inválidos.";
                return RedirectToAction(nameof(Index));
            }

            if (livro.QuantidadeEstoque <= 0)
            {
                TempData["Erro"] = "Livro indisponível.";
                return RedirectToAction(nameof(Index));
            }

            if (livro.FaixaEtaria >= 18 &&
                usuario.Idade < 18)
            {
                TempData["Erro"] =
                    "Usuário não possui idade suficiente.";

                return RedirectToAction(nameof(Index));
            }

            bool jaPossui =
                await _db.Emprestimos.AnyAsync(x =>
                    x.UsuarioId == usuario.Id &&
                    x.LivroId == livro.Id &&
                    x.DataRealDevolucao == null);

            if (jaPossui)
            {
                TempData["Erro"] =
                    "Você já possui este livro emprestado.";

                return RedirectToAction(nameof(Index));
            }

            var emprestimo = new Emprestimo
            {
                UsuarioId = usuario.Id,
                LivroId = livro.Id,
                DataEmprestimo = DateTime.SpecifyKind(
                    DateTime.Today,
                    DateTimeKind.Utc),
                DataPrevistaDevolucao = DateTime.SpecifyKind(
                    DateTime.Today.AddDays(14),
                    DateTimeKind.Utc),
                Status = "Emprestado",
                Multa = 0
            };

            livro.QuantidadeEstoque--;

            _db.Emprestimos.Add(emprestimo);

            await _db.SaveChangesAsync();

            TempData["Sucesso"] =
                "Empréstimo realizado com sucesso.";

            return RedirectToAction(nameof(Historico));
        }

        // Tela de devolução
        public async Task<IActionResult> Devolver(int id)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (EhAdministrador())
            {
                TempData["Erro"] =
                    "Administradores não podem devolver livros.";

                return RedirectToAction(nameof(Historico));
            }

            int usuarioId =
                HttpContext.Session.GetInt32("UsuarioId")!.Value;

            var emprestimo = await _db.Emprestimos
                .Include(x => x.Usuario)
                .Include(x => x.Livro)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (emprestimo == null)
                return NotFound();

            if (emprestimo.UsuarioId != usuarioId)
            {
                TempData["Erro"] =
                    "Você só pode devolver seus próprios empréstimos.";

                return RedirectToAction(nameof(Historico));
            }

            return View(emprestimo);
        }

        // Confirmar devolução
        [HttpPost, ActionName("Devolver")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DevolverConfirmado(int id)
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            if (EhAdministrador())
            {
                TempData["Erro"] =
                    "Administradores não podem devolver livros.";

                return RedirectToAction(nameof(Historico));
            }

            int usuarioId =
                HttpContext.Session.GetInt32("UsuarioId")!.Value;

            var emprestimo = await _db.Emprestimos
                .Include(x => x.Livro)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (emprestimo == null)
                return NotFound();

            if (emprestimo.UsuarioId != usuarioId)
            {
                TempData["Erro"] =
                    "Você só pode devolver seus próprios empréstimos.";

                return RedirectToAction(nameof(Historico));
            }

            if (emprestimo.DataRealDevolucao != null)
            {
                TempData["Erro"] =
                    "Este empréstimo já foi devolvido.";

                return RedirectToAction(nameof(Historico));
            }

            emprestimo.DataRealDevolucao =
                DateTime.SpecifyKind(
                    DateTime.Today,
                    DateTimeKind.Utc);

            emprestimo.Livro!.QuantidadeEstoque++;

            if (emprestimo.DataRealDevolucao >
                emprestimo.DataPrevistaDevolucao)
            {
                int dias =
                    (emprestimo.DataRealDevolucao.Value -
                     emprestimo.DataPrevistaDevolucao).Days;

                emprestimo.Multa = dias * 2;
                emprestimo.Status = "Atrasado";
            }
            else
            {
                emprestimo.Status = "Devolvido";
            }

            await _db.SaveChangesAsync();

            TempData["Sucesso"] =
                "Devolução registrada com sucesso.";

            return RedirectToAction(nameof(Historico));
        }

        // Histórico
        public async Task<IActionResult> Historico()
        {
            if (!EstaLogado())
                return RedirectToAction("Login", "Auth");

            List<Emprestimo> lista;

            if (EhAdministrador())
            {
                lista = await _db.Emprestimos
                    .Include(x => x.Usuario)
                    .Include(x => x.Livro)
                    .OrderByDescending(x => x.DataEmprestimo)
                    .ToListAsync();
            }
            else
            {
                int usuarioId =
                    HttpContext.Session.GetInt32("UsuarioId")!.Value;

                lista = await _db.Emprestimos
                    .Include(x => x.Usuario)
                    .Include(x => x.Livro)
                    .Where(x => x.UsuarioId == usuarioId)
                    .OrderByDescending(x => x.DataEmprestimo)
                    .ToListAsync();
            }

            return View(lista);
        }
    }
}