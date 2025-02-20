using Microsoft.AspNetCore.Mvc;
using Models;
using System.Diagnostics;
using proyecto.Models;
using proyecto.Controllers;
using ViewModels;
using System.Security.Claims;


namespace mvc.Controllers
{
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
            _logger.LogWarning("Intento de acceso no autorizado a Tableros.");
            return RedirectToAction("Index", "Login");
        }

        int idUsuario = int.Parse(userId);

        _logger.LogInformation("El usuario accedió a la lista de tableros.");

        var tableros = _tablerosRepository.GetTablerosPorRol(idUsuario, userRole);
      return View(tableros);
    }

    [HttpGet]
    [Route("Agregar")]
    public IActionResult Agregar()
    {
      var usuarios = _usuariosRepository.GetUsuarios();
      var viewModel = new ViewModels.AltaTableroViewModel
      {
        Usuarios = usuarios,
      };
      return View(viewModel);
    }

    [HttpGet]
    [Route("DetallesTablero/{id}")]
    public IActionResult DetallesTablero(int id)
    {

      var tablero = _tablerosRepository.BuscaTableroPorID(id);
      if (tablero == null)
      {
        return RedirectToAction("Index");
      }
      var tareas = _tareasRepository.GetTareas(id);
      var usuarios = _usuariosRepository.GetUsuarios();
      var viewModel = new ViewModels.TableroViewModel
      {
        Tablero = tablero,
        Tareas = tareas,
        Usuarios = usuarios,
      };
      return View(viewModel);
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

      var usuarioExiste = _usuariosRepository.BuscaUsuarioPorID(tablero_vm.IdUsuarioPropietario);

      if (!ModelState.IsValid)
      {
        return RedirectToAction("Index");
      }
      Tablero tablero = new Tablero
      {
        IdUsuarioPropietario = tablero_vm.IdUsuarioPropietario,
        Nombre = tablero_vm.Nombre,
        Descripcion= tablero_vm.Descripcion,
      };
      _tablerosRepository.CrearTablero(tablero);
      return RedirectToAction("Index");
    }

    [Route("Eliminar/{id}")]
    public IActionResult Eliminar(int id)
    {
      Console.WriteLine($"ID recibido: {id}");
      try
      {
        _tablerosRepository.Delete(id);
        return RedirectToAction("Index");
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error: {ex.Message}");
        return StatusCode(500, "No se pudo eliminar el usuario");
      }
    }

    [HttpGet]
    [Route("Modificar/{id}")]
    public IActionResult Modificar(int id)
    {
      var tablero = _tablerosRepository.BuscaTableroPorID(id);
      if (tablero == null)
      {
        return NotFound("Tablero no encontrado");
      }

      var usuarios = _usuariosRepository.GetUsuarios();
      var tablero_vm = new ModificarTableroViewModel(tablero)
     {
        IdUsuarioPropietario = tablero.IdUsuarioPropietario,
        Nombre = tablero.Nombre,
        Descripcion = tablero.Descripcion,
        Usuarios = usuarios ?? new List<Usuario>() //evito q sea null

      };

      return View(tablero_vm);
    }




    

    [HttpGet]
    [Route("ListarPorTablero")]
    public IActionResult ListarPorTablero(int id)
    {
      var tablero = _tablerosRepository.BuscaTableroPorID(id);

      if (tablero == null)
      {
        TempData["Error"] = "No se encontró un tablero con ese ID.";
        return RedirectToAction("Index");
      }

      return View("DetallesTablero", tablero);
    }

    [HttpGet]
    [Route("ListarPorUsuario")]
    public IActionResult ListarPorUsuario(int id)
    {
      if (id == null)
      {
        return RedirectToAction("Index");
      }

      var tablero = _tablerosRepository.GetTablerosPorUsuario(id);

      if (tablero == null)
      {
        return RedirectToAction("Index");
      }

      return View(tablero);
    }

    [HttpGet]
    [Route("BuscarPorUsuario")]
    public IActionResult BuscarPorUsuario(int id)
    {
      var tableros = _tablerosRepository.GetTablerosPorUsuario(id);
      if (tableros == null || !tableros.Any())
      {
        TempData["Error"] = "No se encontraron tableros para este usuario.";
        return RedirectToAction("Index");
      }
      return View("Index", tableros);
    }
  }
}
