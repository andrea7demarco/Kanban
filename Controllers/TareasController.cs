using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using proyecto.Controllers;
using ViewModels;
using ViewModelsTareas;  


namespace mvc.Controllers
{
  [ApiController]
  [Authorize]
  [Route("[controller]")]
  public class TareasController : BaseController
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

/*    [HttpPost]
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
*/
[HttpPost]
[Route("GuardarTarea")]
public IActionResult GuardarTarea([FromBody] AltaTareaViewModel tarea_vm)
{
    if (!ModelState.IsValid)
    {
        // Si el ViewModel no es válido, devuelve los errores de validación
        return BadRequest(ModelState);
    }

    try
    {
        var nuevaTarea = new Tarea
        {
            Nombre = tarea_vm.Nombre,
            Descripcion = tarea_vm.Descripcion,
            IdTablero = tarea_vm.IdTablero,
            Estado = tarea_vm.Estado,
            Color = tarea_vm.Color,
            IdUsuarioAsignado = tarea_vm.IdUsuarioAsignado
        };

        _tareasRepository.CrearTarea(nuevaTarea);

        // Devuelve una respuesta JSON con el ID de la nueva tarea
        return Ok(new { id = nuevaTarea.Id });
    }
    catch (Exception ex)
    {
        // Maneja errores internos del servidor
        return StatusCode(500, new { error = "Error interno al guardar la tarea: " + ex.Message });
    }
}

/*[HttpPut("AsignarUsuario")]
public IActionResult AsignarUsuario([FromBody] AsignarTareaViewModel request)
{
    try5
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



 


 /*   [HttpPut]
    [Route("ModificarTarea")]
    public IActionResult ModificarTarea([FromBody] Tarea tarea)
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

        return NoContent();
      }
      catch (Exception ex)
      {
        return StatusCode(500, $"Error interno: {ex.Message}");
      }
    }
*/

    [HttpPut]
[Route("ModificarTarea")]
public IActionResult ModificarTarea([FromBody] ModificarTareaViewModel tareaVm)
{
    if (!ModelState.IsValid)
    {
        TempData["Error"] = "Datos inválidos.";
        return RedirectToAction("Index"); // Redirige a Index del controlador Home
    }

    try
    {
        var tarea = new Tarea(tareaVm);
        _tareasRepository.ModificarTarea(tareaVm.Id, tarea);

        return RedirectToAction("Index");
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Error interno: {ex.Message}");
    }
}

[HttpGet]
        [Route("Modificar/{id}")]
        public IActionResult Modificar(int id)
        {
          var tarea = _tareasRepository.BuscarTareaPorID(id);
          if (tarea == null)
          {
            return NotFound("Tarea no encontrada.");
          }

          var tarea_vm = new ModificarTareaViewModel(tarea)
          {
            Nombre = tarea.Nombre,
            Descripcion = tarea.Descripcion,
            Color = tarea.Color,
            Estado = tarea.Estado,
            IdUsuarioAsignado = tarea.IdUsuarioAsignado
          };
          return View(tarea_vm);
        }


  }

}
