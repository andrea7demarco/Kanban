using Microsoft.AspNetCore.Mvc;
using Models;
using System.Diagnostics;
using proyecto.Models;
using proyecto.Controllers;
using ViewModelsUsuarios;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;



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

[Authorize(Roles = "Administrador")]
[HttpGet]
public IActionResult Index()
{
    try
    {
        _logger.LogInformation("Cargando lista de usuarios.");
        var usuarios = _usuariosRepository.GetUsuarios();

        if (usuarios == null || !usuarios.Any())
        {
            _logger.LogInformation("No se encontraron usuarios.");
            TempData["Mensaje"] = "No hay usuarios disponibles.";
        }
        else
        {
            _logger.LogInformation($"Se encontraron {usuarios.Count} usuarios en la base de datos.");
        }

        var viewModel = new ListarUsuariosViewModel
        {
            Usuarios = usuarios
        };

        var userId = User.FindFirstValue("UserId");

        return View(viewModel);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error al obtener la lista de usuarios.");
        TempData["Mensaje"] = "Hubo un error al cargar los usuarios.";
        return View(new ListarUsuariosViewModel());
    }
}

 [HttpGet("Perfil/{id}")]
    public IActionResult Perfil(int id)
    {

      var usuario = _usuariosRepository.BuscaUsuarioPorID(id);
      return View(usuario);

    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    [Route("Agregar")]
    public IActionResult Agregar()
    {
      _logger.LogInformation("Acceso a la vista de agregar usuario.");
      return View();
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [Route("GuardarUsuario")]
    public IActionResult GuardarUsuario([FromForm] AltaUsuarioViewModel usuario_vm)
    {
      if (!ModelState.IsValid)
      {
        _logger.LogWarning("Intento de guardar usuario fallido debido a datos inválidos en el formulario.");
        return View("Agregar", usuario_vm);
      }

      try
      {
        Usuario usuario = new Usuario
        {
          NombreDeUsuario = usuario_vm.NombreDeUsuario,
          Password = usuario_vm.Password,
          Rol = usuario_vm.Rol
        };

        _logger.LogInformation($"Intentando crear el usuario {usuario.NombreDeUsuario}.");

        bool creado = _usuariosRepository.CrearUsuario(usuario);

        if (!creado)
        {
          _logger.LogWarning($"El usuario {usuario.NombreDeUsuario} ya existe.");
          ViewBag.ErrorMessage = "El nombre de usuario ya está en uso.";
          return View("Agregar", usuario_vm);
        }

        _logger.LogInformation($"Usuario {usuario.NombreDeUsuario} creado exitosamente.");
        return RedirectToAction("Index");
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, $"Error al intentar crear el usuario {usuario_vm.NombreDeUsuario}.");
        ViewBag.ErrorMessage = "Ocurrió un error inesperado.";
        return View("Agregar", usuario_vm);
      }
    }


    [Authorize(Roles = "Administrador")]
    [Route("Eliminar/{id}")]
    public IActionResult Eliminar(int id)
    {
      try
      {
        _logger.LogInformation($"Intentando eliminar el usuario con ID {id}...");

        if (!_usuariosRepository.Delete(id))
        {
          _logger.LogWarning($"No se encontró el usuario con ID {id}.");
          TempData["ErrorMessage"] = "No se pudo eliminar el usuario porque tiene tareas pendientes.";
          return RedirectToAction("Index");
        }

        _logger.LogInformation($"Usuario con ID {id} eliminado correctamente.");
        return RedirectToAction("Index");
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, $"Error al intentar eliminar el usuario con ID {id}.");
        TempData["ErrorMessage"] = "Ocurrió un error inesperado.";
        return RedirectToAction("Index");
      }
    }



[HttpGet]
[Route("Modificar/{id}")]
public IActionResult Modificar(int id)
{
    try
    {
        _logger.LogInformation("Iniciando la búsqueda del usuario con ID: {Id}", id);

        var usuario = _usuariosRepository.BuscaUsuarioPorID(id);
        if (usuario == null)
        {
            _logger.LogWarning("Usuario con ID {Id} no encontrado", id);
            return NotFound("Usuario no encontrado");
        }

        _logger.LogInformation("Usuario con ID {Id} encontrado.", id);

        var usuario_vm = new ModificarUsuarioViewModel(usuario)
        {
            Id = usuario.Id,
            NombreDeUsuario = usuario.NombreDeUsuario,
            Password = usuario.Password,
            Rol = usuario.Rol
        };

        return View(usuario_vm);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error al intentar obtener el usuario con ID: {Id}", id);
        return StatusCode(500, "Ocurrió un error al procesar la solicitud");
    }
}


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
      return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    }

[HttpPost]
public IActionResult ModificarUsuario([FromForm] ModificarUsuarioViewModel usuario_vm)
{
    _logger.LogInformation("Iniciando la modificación del usuario con ID: {UserId}", usuario_vm.Id);

    if (!ModelState.IsValid)
    {
        _logger.LogWarning("Los datos del usuario con ID: {UserId} no son válidos.", usuario_vm.Id);
        return View(usuario_vm);
    }

    try
    {
        // Verificar si el nombre de usuario ya existe (excluyendo al usuario que estamos modificando)
        Usuario nombreUsuarioExistente = _usuariosRepository.BuscaUsuarioPorID(usuario_vm.Id);
        if (nombreUsuarioExistente is null)
        {
            _logger.LogWarning("El nombre de usuario {NombreDeUsuario} ya está en uso.", usuario_vm.NombreDeUsuario);
            ModelState.AddModelError("NombreDeUsuario", "El nombre de usuario ya está en uso.");
            return View(usuario_vm);
        }

        // Si no existe, proceder con la modificación
        var usuariovm = new Usuario(usuario_vm);
        _usuariosRepository.ModificarUsuario(usuario_vm.Id, usuariovm);

        _logger.LogInformation("Usuario con ID: {UserId} modificado exitosamente.", usuario_vm.Id);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error al modificar el usuario con ID: {UserId}", usuario_vm.Id);
        return View(usuario_vm);
    }

    _logger.LogInformation("Redirigiendo a la acción correspondiente después de modificar el usuario con ID: {UserId}", usuario_vm.Id);


    if (User.IsInRole("Operador"))
    {
        return RedirectToAction("Perfil", "Usuarios", new { id = usuario_vm.Id });
    }
    else if (User.IsInRole("Administrador"))
    {
        return RedirectToAction("Index", "Usuarios");
    }

    return RedirectToAction("Index", "Perfil", new { id = usuario_vm.Id });
}


  }
}
