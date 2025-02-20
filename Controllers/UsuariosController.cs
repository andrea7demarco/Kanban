using Microsoft.AspNetCore.Mvc;
using Models;
using System.Diagnostics;
using proyecto.Models;
using proyecto.Controllers;
using ViewModelsUsuarios;
using Microsoft.AspNetCore.Authorization;


namespace mvc.Controllers
{
  [Authorize]
  [ApiController]
  [Route("[controller]")]
  public class UsuariosController : BaseController
  {
    private readonly IUsuariosRepository _usuariosRepository;
    private readonly ILogger<UsuariosController> _logger;

    public UsuariosController(ILogger<UsuariosController> logger, IUsuariosRepository usuariosRepository)
    {
      _logger = logger;
      _usuariosRepository = usuariosRepository;
    }

    [HttpGet]
    public IActionResult Index()
    {
      var usuarios = _usuariosRepository.GetUsuarios();
      return View(usuarios);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    [Route("Agregar")]
    public IActionResult Agregar()
    {
      return View();
    }
    [HttpGet]
    [Route("Modificar/{id}")]
    public IActionResult Modificar(int id)
    {
      var usuario = _usuariosRepository.BuscaUsuarioPorID(id);
      if (usuario == null)
      {
        return NotFound("Usuario no encontrado");
      }
      var usuario_vm = new ModificarUsuarioViewModel(usuario)
      {
        Id = usuario.Id,
        NombreDeUsuario = usuario.NombreDeUsuario,
        Password = usuario.Password,
        Rol = usuario.Rol

      };
      return View(usuario_vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
      return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpPost]
    [Route("GuardarUsuario")]
    public IActionResult GuardarUsuario([FromForm] AltaUsuarioViewModel usuario_vm)
    {
      if (!ModelState.IsValid)
      {
        return RedirectToAction("Agregar");
      }
      Usuario usuario = new Usuario
      {
        NombreDeUsuario = usuario_vm.NombreDeUsuario,
        Password = usuario_vm.Password,
        Rol = usuario_vm.Rol
      };
      _usuariosRepository.CrearUsuario(usuario);
      return RedirectToAction("Index");
    }
    
    [Authorize(Roles = "Administrador")]
    [Route("Eliminar/{id}")]
    public IActionResult Eliminar(int id)
    {
      try
      {
        _usuariosRepository.Delete(id);
        return RedirectToAction("Index");
      }
      catch (Exception ex)
      {
        return StatusCode(500, "No se pudo eliminar el usuario");
      }
    }

    [HttpPost]
    public IActionResult ModificarUsuario([FromForm] ModificarUsuarioViewModel usuario_vm)
    {
      if (!ModelState.IsValid)
      {
        // Si el modelo no es válido, devolvemos la misma vista para mostrar los errores.
        return View(usuario_vm); // Devolver la misma vista con los errores de validación
      }

      var usuariovm = new Usuario(usuario_vm);
      _usuariosRepository.ModificarUsuario(usuario_vm.Id, usuariovm);

      // Si todo está bien, redirigir a la acción Index
      return RedirectToAction("Index");
    }
  }
}
