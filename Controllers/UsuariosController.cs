using Microsoft.AspNetCore.Mvc;
using Models;
using System.Diagnostics;

namespace mvc.Controllers
{
    [ApiController]
    [Route("Usuarios")]
    public class UsuariosController : Controller
    {
        // Referencia al repositorio
        private readonly UsuariosRepository _usuariosRepository;
        private readonly ILogger<UsuariosController> _logger;

        public UsuariosController(ILogger<UsuariosController> logger)
        {
            _logger = logger;
            _usuariosRepository = new UsuariosRepository(@"Data Source = DB/Kanban.db;Cache=Shared");
        }

        [HttpGet]
        [Route("")]
        public IActionResult Index()
        {
            var usuarios = _usuariosRepository.GetUsuarios();
            return View(usuarios);
        }

        [HttpGet]
        [Route("Agregar")]
        public IActionResult Agregar()
        {
            return View();
        }

        [HttpGet]
        [Route("Privacy")]
        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        [Route("GuardarUsuario")]
        public IActionResult GuardarUsuario([FromForm] Usuario usuario)
        {
            _usuariosRepository.CrearUsuario(usuario);
            return RedirectToAction("Index");
        }
    }
}
