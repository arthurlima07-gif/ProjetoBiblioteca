using Microsoft.AspNetCore.Mvc;

namespace BibliotecaMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null) 
                return RedirectToAction("Login", "Auth"); 
            
            return View();
        }
    }
}