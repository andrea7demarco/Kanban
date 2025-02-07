using Microsoft.AspNetCore.Mvc;
using Models;
using System.Diagnostics;
using System.Net.Cache;
using Microsoft.Extensions.Logging;
using proyecto.Models;

namespace mvc.Controllers
{
  [ApiController]
  [Route("Tableros")]
  public class TablerosController : Controller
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
    [Route("")]
    public IActionResult Index()
    {
      var tableros = _tablerosRepository.GetTableros();

      return View(tableros);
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
    public IActionResult GuardarTablero([FromForm] Tablero tablero)
    {
      if (ModelState.IsValid)
      {
        var nuevoTablero = _tablerosRepository.CrearTablero(tablero);
        return RedirectToAction("Index");
      }
      return View(tablero);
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
      var usuario = _tablerosRepository.BuscaTableroPorID(id);
      if (usuario == null)
      {
        return NotFound("Usuario no encontrado");
      }
      return View(usuario);
    }

    [HttpPost]
    public IActionResult ModificarTablero([FromForm] Tablero tablero)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest("Datos inválidos.");
        Tablero entidad = _tablerosRepository.BuscaTableroPorID(tablero.Id);
        if (entidad == null)
          return NotFound("Usuario no encontrado.");

        entidad.IdUsuarioPropietario = tablero.IdUsuarioPropietario;
        entidad.Nombre = tablero.Nombre;
        entidad.Descripcion = tablero.Descripcion;

        _tablerosRepository.ModificarTablero(entidad.Id, entidad);
        return RedirectToAction("Index");
      }
      catch (Exception ex)
      {
        return StatusCode(500, $"Error interno: {ex.Message}");
      }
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
