using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using proyecto.Services;
using proyecto.ViewModels;
using System.Security.Claims;
using System.Threading.Tasks;

namespace proyecto.Controllers
{
    [Route("[controller]")]
    public class LoginController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogger<LoginController> _logger;

        public LoginController(IAuthService authService, ILogger<LoginController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var isAuthenticated = User.Identity?.IsAuthenticated ?? false;

            var model = new LoginViewModel
            {
                IsAuthenticated = isAuthenticated
            };

            return View(model);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                model.ErrorMessage = "Por favor ingrese su nombre de usuario y contraseña.";
                return View("Index", model);
            }

            var loginResult = await _authService.Login(model.Username, model.Password);

            if (loginResult)
            {
                return RedirectToAction("Index", "Tableros");
            }

            model.ErrorMessage = "Credenciales inválidas.";
            model.IsAuthenticated = false;

            return View("Index", model);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Logout()
        {
            // Cerrar sesión (eliminar la cookie de autenticación)
            await _authService.Logout();

            // Redirigir a la vista de login
            return RedirectToAction("Index");
        }
    }
}