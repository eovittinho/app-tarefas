using Microsoft.AspNetCore.Mvc;
using app_tarefas.Models;

namespace app_tarefas.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            // Aqui você faria a autenticação real
            // Se sucesso: return RedirectToAction("Index", "Home");
            // Se falha: ModelState.AddModelError("", "Login inválido"); return View(model);
            return RedirectToAction("Index", "Tarefas");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            // Aqui você faria o registro real
            // Se sucesso: return RedirectToAction("Login");
            // Se falha: ModelState.AddModelError("", "Registro inválido"); return View(model);
            return RedirectToAction("Login");
        }
    }
}
