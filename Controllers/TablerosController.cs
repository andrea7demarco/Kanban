using Microsoft.AspNetCore.Mvc;
using Models;
using System.Diagnostics;
using proyecto.Models;
using proyecto.Controllers;
using ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;


namespace mvc.Controllers
{
  [Authorize]
  [ApiController]
  [Route("[controller]")]
  public class TablerosController : BaseController
  {
    private readonly ITablerosRepository _tablerosRepository;
    private readonly ITareasRepository _tareasRepository;
    private readonly IUsuariosRepository _usuariosRepository;
    private readonly ILogger<TablerosController> _logger;

    public TablerosController(ILogger<TablerosController> logger, ITablerosRepository tablerosRepository, ITareasRepository tareasRepository, IUsuariosRepository usuariosRepository)
    {
      _logger = logger;
      _tablerosRepository = tablerosRepository;
      _tareasRepository = tareasRepository;
      _usuariosRepository = usuariosRepository;
    }

    [HttpGet]
    public IActionResult Index()
    {
      var userId = User.FindFirstValue("UserId");
      var userRole = User.FindFirstValue(ClaimTypes.Role);

      if (string.IsNullOrEmpty(userId))
      {
        _logger.LogWarning("Intento de acceso no autorizado a Tableros. Usuario no autenticado.");
        return RedirectToAction("Index", "Login");
      }

      int idUsuario = int.Parse(userId);

      _logger.LogInformation($"Usuario con ID {idUsuario} y rol {userRole} accedió a la lista de tableros.");

      var tableros = _tablerosRepository.GetTablerosPorRol(idUsuario, userRole);

      if (tableros == null || !tableros.Any())
      {
        _logger.LogInformation($"No se encontraron tableros para el usuario con ID {idUsuario} y rol {userRole}.");
      }

      var tablerosViewModel = tableros.Select(tablero => new ListarTableroViewModel
      {
        Id = tablero.Id,
        IdUsuarioPropietario = tablero.IdUsuarioPropietario,
        Nombre = tablero.Nombre,
        Descripcion = tablero.Descripcion,
        NombrePropietario = _usuariosRepository.BuscaUsuarioPorID(tablero.IdUsuarioPropietario)?.NombreDeUsuario ?? "Desconocido"
      }).ToList();


      return View(tablerosViewModel);

    }



    [HttpGet]
    [Route("Agregar")]
    public IActionResult Agregar()
    {
      _logger.LogInformation("Iniciando el método Agregar en el controlador de Tableros.");

      try
      {
        var usuarios = _usuariosRepository.GetUsuarios();
        _logger.LogInformation("Se obtuvieron {Count} usuarios del repositorio.", usuarios.Count());

        var viewModel = new ViewModels.AltaTableroViewModel();

        return View("Agregar",viewModel);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Ocurrió un error al intentar obtener la lista de usuarios en Agregar.");
        return StatusCode(500, "Ocurrió un error interno.");
      }
    }


    [HttpGet]
    [Route("DetallesTablero/{id}")]
    public IActionResult DetallesTablero(int id)
    {
      _logger.LogInformation("Iniciando DetallesTablero para el ID {Id}.", id);

      try
      {
        var tablero = _tablerosRepository.BuscaTableroPorID(id);
        if (tablero == null)
        {
          _logger.LogWarning("No se encontró un tablero con el ID {Id}. Redirigiendo a Index.", id);
          return RedirectToAction("Index");
        }

        var tareas = _tareasRepository.GetTareas(id);
        var usuarios = _usuariosRepository.GetUsuarios();
        var usuario = _usuariosRepository.BuscaUsuarioPorID(tablero.IdUsuarioPropietario);

        _logger.LogInformation("Tablero encontrado: {TableroNombre} con {TareasCount} tareas y {UsuariosCount} usuarios.",
            tablero.Nombre, tareas.Count(), usuarios.Count());

        var viewModel = new ViewModels.ListarTareasViewModel
        {
          Tablero = tablero,
          Tareas = tareas,
          Usuarios = usuarios,
          Usuario = usuario,

        };

        return View(viewModel);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Ocurrió un error en DetallesTablero para el ID {Id}.", id);
        return StatusCode(500, "Ocurrió un error interno.");
      }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
      return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpPost]
    [Route("GuardarTablero")]
    public IActionResult GuardarTablero([FromForm] AltaTableroViewModel tablero_vm)
    {
      _logger.LogInformation("Intentando guardar un nuevo tablero para el usuario {IdUsuario}.", tablero_vm.IdUsuarioPropietario);

      try
      {
        if (!ModelState.IsValid)
        {
          _logger.LogWarning("El modelo recibido para GuardarTablero no es válido.");
          return View(tablero_vm);
        }

        var usuarioExiste = _usuariosRepository.BuscaUsuarioPorID(tablero_vm.IdUsuarioPropietario);
        if (usuarioExiste == null)
        {
          _logger.LogWarning("El usuario con ID {IdUsuario} no existe. No se puede crear el tablero.", tablero_vm.IdUsuarioPropietario);
          return RedirectToAction("Index");
        }

        Tablero tablero = new Tablero
        {
          IdUsuarioPropietario = tablero_vm.IdUsuarioPropietario,
          Nombre = tablero_vm.Nombre,
          Descripcion = tablero_vm.Descripcion,
        };

        _tablerosRepository.CrearTablero(tablero);
        _logger.LogInformation("Tablero '{NombreTablero}' creado exitosamente con ID {IdUsuario}.", tablero.Nombre, tablero.IdUsuarioPropietario);

        return RedirectToAction("Index");
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Ocurrió un error al intentar guardar el tablero para el usuario {IdUsuario}.", tablero_vm.IdUsuarioPropietario);
        return StatusCode(500, "Ocurrió un error interno.");
      }
    }

[Route("Eliminar/{id}")]
public IActionResult Eliminar(int id)
{
    try
    {
        var userId = User.FindFirstValue("UserId");
        var userRole = User.FindFirstValue(ClaimTypes.Role);

        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("Intento de acceso no autorizado. Usuario no autenticado.");
            return RedirectToAction("Index", "Login");
        }

        var tablero = _tablerosRepository.BuscaTableroPorID(id);
        if (tablero == null)
        {
            _logger.LogWarning($"No se encontró el tablero con ID {id}.");
            TempData["ErrorMessage"] = "El tablero no existe.";
            return RedirectToAction("Index");
        }

        if (userRole != "Administrador" && tablero.IdUsuarioPropietario != int.Parse(userId))
        {
            _logger.LogWarning($"Usuario con ID {userId} no tiene permiso para eliminar el tablero con ID {id}.");
            TempData["ErrorMessage"] = "No tienes permisos para eliminar este tablero.";
            return RedirectToAction("Index");
        }

        _logger.LogInformation($"Usuario con ID {userId} y rol {userRole} tiene permiso para eliminar el tablero con ID {id}.");

        if (!_tablerosRepository.Delete(id))
        {
            _logger.LogWarning($"No se pudo eliminar el tablero con ID {id} porque tiene tareas pendientes.");
            TempData["ErrorMessage"] = "No se pudo eliminar el tablero porque tiene tareas pendientes.";
            return RedirectToAction("Index");
        }

        _logger.LogInformation($"Tablero con ID {id} eliminado correctamente.");
        return RedirectToAction("Index");
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error al intentar eliminar el tablero con ID {id}.");
        TempData["ErrorMessage"] = "Ocurrió un error inesperado.";
        return RedirectToAction("Index");
    }
}


    [HttpGet]
    [Route("Modificar/{id}")]
    public IActionResult Modificar(int id)
    {
      _logger.LogInformation("Solicitud para modificar el tablero con ID {TableroId} recibida.", id);

      var tablero = _tablerosRepository.BuscaTableroPorID(id);
      if (tablero == null)
      {
        _logger.LogWarning("Intento de modificar un tablero con ID {TableroId}, pero no se encontró en la base de datos.", id);
        return NotFound("Tablero no encontrado");
      }

      var usuarios = _usuariosRepository.GetUsuarios();
      var tablero_vm = new ModificarTableroViewModel(tablero)
      {
        Nombre = tablero.Nombre,
        Descripcion = tablero.Descripcion,
      };

      _logger.LogInformation("Tablero con ID {TableroId} cargado correctamente para su modificación.", id);
      return View(tablero_vm);
    }


    [HttpPost]
    public IActionResult ModificarTablero([FromForm] ModificarTableroViewModel tablero_vm)
    {
      _logger.LogInformation("Iniciando la modificación del tablero con ID: {tableroId}", tablero_vm.Id);

      if (!ModelState.IsValid)
      {

        _logger.LogWarning("Los datos del tablero con ID: {tableroId} no son válidos.", tablero_vm.Id);

        return View(tablero_vm);
      }

      try
      {
        var tablerovm = new Tablero(tablero_vm);
        _tablerosRepository.ModificarTablero(tablero_vm.Id, tablerovm);


        _logger.LogInformation("Tablero con ID: {tableroId} modificado exitosamente.", tablero_vm.Id);
      }
      catch (Exception ex)
      {

        _logger.LogError(ex, "Error al modificar el tablero con ID: {tableroId}", tablero_vm.Id);

        return View(tablero_vm);
      }


      _logger.LogInformation("Redirigiendo a la acción Index después de modificar el tablero");
      return RedirectToAction("Index");
    }


    [HttpGet]
    [Route("ListarPorTablero")]
    public IActionResult ListarPorTablero(int id)
    {
      _logger.LogInformation("Solicitud para listar tablero con ID {TableroId} recibida.", id);

      var tablero = _tablerosRepository.BuscaTableroPorID(id);

      if (tablero == null)
      {
        _logger.LogWarning("No se encontró un tablero con ID {TableroId}.", id);
        TempData["Error"] = "No se encontró un tablero con ese ID.";
        return RedirectToAction("Index");
      }

      _logger.LogInformation("Tablero con ID {TableroId} encontrado correctamente.", id);
      return View("DetallesTablero", tablero);
    }


    [HttpGet]
    [Route("ListarPorUsuario")]
    public IActionResult ListarPorUsuario(int id)
    {
      _logger.LogInformation("Solicitud para listar tableros del usuario con ID {UsuarioId} recibida.", id);
      if (id == 0)
      {
        _logger.LogWarning("ID de usuario no válido (ID: {UsuarioId}). Redirigiendo a Index.", id);
        return RedirectToAction("Index");
      }
      var tableros = _tablerosRepository.GetTablerosPorUsuario(id);
      if (tableros == null || !tableros.Any())
      {
        _logger.LogWarning("No se encontraron tableros para el usuario con ID {UsuarioId}.", id);
        return RedirectToAction("Index");
      }
      _logger.LogInformation("{Count} tableros encontrados para el usuario con ID {UsuarioId}.", tableros.Count(), id);
      return View(tableros);
    }

    [HttpGet]
    [Route("BuscarPorUsuario")]
    public IActionResult BuscarPorUsuario(int id)
    {
      _logger.LogInformation("Solicitud para buscar tableros del usuario con ID {UsuarioId} recibida.", id);
      var tableros = _tablerosRepository.GetTablerosPorUsuario(id);
      if (tableros == null || !tableros.Any())
      {
        _logger.LogWarning("No se encontraron tableros para el usuario con ID {UsuarioId}.", id);
        TempData["Error"] = "No se encontraron tableros para este usuario.";
        return RedirectToAction("Index");
      }
      _logger.LogInformation("{Count} tableros encontrados para el usuario con ID {UsuarioId}.", tableros.Count(), id);
      return View("Index", tableros);
    }
  }
}
