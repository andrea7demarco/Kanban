using Microsoft.AspNetCore.Mvc;
using Models;
using ViewModels; // Add this line to include the namespace for AsignarTareaViewModel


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

    [Route("Eliminar/{id}")]
    public IActionResult Eliminar(int id)
    {
      try
      {
        _tareasRepository.Delete(id);
        return RedirectToAction("DetallesTablero", "Tableros");
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error: {ex.Message}");
        return StatusCode(500, "No se pudo eliminar el usuario");
      }
    }

    [HttpPost]
    [Route("GuardarTarea")]
    public IActionResult GuardarTarea([FromBody] Tarea nuevaTarea)
    {
      if (ModelState.IsValid)
      {
        _tareasRepository.CrearTarea(nuevaTarea);
        return RedirectToAction("DetallesTablero", "Tableros", new { id = nuevaTarea.IdTablero });
      }
      return View();
    }

/*[HttpPut("AsignarUsuario")]
public IActionResult AsignarUsuario([FromBody] AsignarTareaViewModel request)
{
    try
    {
        if (request == null || request.IdTarea == 0)
        {
            return BadRequest("Datos de la tarea no válidos.");
        }
        var tarea = _tareasRepository.BuscarTareaPorID(request.IdTarea);
        if (tarea == null)
        {
            return NotFound("Tarea no encontrada.");
        }
        _tareasRepository.AsignarUsuarioATarea(request.IdUsuarioAsignado, request.IdTarea);

        return RedirectToAction("DetallesTablero", new { id = tarea.IdTablero });
    }
    catch (Exception ex)
    {
        return BadRequest(ex.Message);
    }
}
  */

  [HttpPut("AsignarUsuario")]
public IActionResult AsignarUsuario([FromBody] AsignarTareaViewModel request)
{
    try
    {
        if (request == null || request.IdTarea == 0)
        {
            return BadRequest(new { message = "Datos de la tarea no válidos." });
        }
        
        var tarea = _tareasRepository.BuscarTareaPorID(request.IdTarea);
        if (tarea == null)
        {
            return NotFound(new { message = "Tarea no encontrada." });
        }

        _tareasRepository.AsignarUsuarioATarea(request.IdUsuarioAsignado, request.IdTarea);

        return Ok(new { message = "Tarea asignada correctamente." }); // 🔹 Asegura que siempre se envíe un JSON
    }
    catch (Exception ex)
    {
        return BadRequest(new { message = "Error al asignar la tarea: " + ex.Message });
    }
}
 


    [HttpPut]
    [Route("ModificarTarea")]
    public IActionResult ModificarTarea([FromForm] Tarea tarea)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest("Datos inválidos.");
        Tarea entidad = _tareasRepository.BuscarTareaPorID(tarea.Id);
        if (entidad == null)
          return NotFound("Tarea no encontrada");

        entidad.Nombre = tarea.Nombre;
        entidad.Estado = tarea.Estado;
        entidad.Descripcion = tarea.Descripcion;
        entidad.Color = tarea.Color;
        entidad.IdUsuarioAsignado = tarea.IdUsuarioAsignado;

        _tareasRepository.ModificarTarea(entidad.Id, entidad);

        return RedirectToAction("Index");
      }
      catch (Exception ex)
      {
        return StatusCode(500, $"Error interno: {ex.Message}");
      }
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








    */
  }

}
