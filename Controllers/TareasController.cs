using Microsoft.AspNetCore.Mvc;
using Models;
using System.Diagnostics;
using System.Net.Cache;
using Microsoft.Extensions.Logging;
using proyecto.Models;
using Models;


namespace mvc.Controllers
{
  [ApiController]
  [Route("Tareas")]
  public class TareasController : Controller
  {
    // Referencia al repositorio
    private readonly ITareasRepository _tareasRepository;
    private readonly ILogger<TareasController> _logger;

    public TareasController(ILogger<TareasController> logger, ITareasRepository tareasRepository)
    {
      _logger = logger;
      _tareasRepository = tareasRepository;
    }

    [HttpGet]
    [Route("")]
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

    [Route("Eliminar/{id}")]
    public IActionResult Eliminar(int id)
    {
      try
      {
        _tareasRepository.Delete(id);
        return RedirectToAction("Index"); //q hagooooo
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error: {ex.Message}");
        return StatusCode(500, "No se pudo eliminar el usuario");
      }
    }

    [HttpPost]
    [Route("GuardarTarea")]
    public IActionResult GuardarTarea([FromForm] int idTablero, [FromForm] EstadoTarea estado)
    {
      if (ModelState.IsValid)
      {
        Tarea nuevaTarea = _tareasRepository.CrearTarea(idTablero);
        return RedirectToAction("DetallesTablero", "Tableros", new { id = idTablero });
      }
      return View();
    }

    /*    [HttpGet]
        [Route("Modificar/{id}")]
        public IActionResult Modificar(int id)
        {
          var usuario = _usuariosRepository.BuscaUsuarioPorID(id);
          if (usuario == null)
          {
            return NotFound("Usuario no encontrado");
          }
          return View(usuario);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
          return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        [Route("GuardarUsuario")]
        public IActionResult GuardarUsuario([FromForm] Usuario usuario)
        {
          _usuariosRepository.CrearUsuario(usuario);
          return RedirectToAction("Index");
        }







        [HttpPost]
        public IActionResult ModificarUsuario([FromForm] Usuario usuario)
        {
          try
          {
            // Valida el modelo recibido
            if (!ModelState.IsValid)
              return BadRequest("Datos inválidos.");

            // Busca el usuario en la base de datos
            Usuario entidad = _usuariosRepository.BuscaUsuarioPorID(usuario.Id);
            if (entidad == null)
              return NotFound("Usuario no encontrado.");

            // Actualiza las propiedades del usuario
            entidad.NombreDeUsuario = usuario.NombreDeUsuario;
            entidad.Password = usuario.Password;
            entidad.Rol = usuario.Rol;

            // Aplica la modificación
            _usuariosRepository.ModificarUsuario(entidad.Id, entidad);

            // Redirige a la lista de usuarios
            return RedirectToAction("Index");
          }
          catch (Exception ex)
          {
            return StatusCode(500, $"Error interno: {ex.Message}");
          }
        }
    */
  }

}
