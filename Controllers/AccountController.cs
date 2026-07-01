using app_to_do.Models;
using app_to_do.Services;
using Microsoft.AspNetCore.Mvc;

namespace app_to_do.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;
        private readonly DogWcfClientService _dogService;
        public AccountController(
            AuthService authService,
            DogWcfClientService dogService)
        {
            _authService = authService;
            _dogService = dogService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            bool valido = true;

            if (valido)
            {
                TempData["Usuario"] = model.Usuario;
                return RedirectToAction("Welcome");
            }

            return RedirectToAction("Error");
        }

        public async Task<IActionResult> Welcome()
        {
            ViewBag.Usuario = TempData["Usuario"];

            var dogModel = await _dogService.ObtenerPerritoDelDia();

            ViewBag.ImagenPerrito = dogModel.ImagenUrl;
            ViewBag.MensajePerrito = dogModel.Mensaje;

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }

}

