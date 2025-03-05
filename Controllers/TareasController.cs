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
        _logger.LogInformation($"Intentando eliminar la tarea con ID {id}");

        // Obtener la tarea antes de eliminarla para conocer el ID del tablero
        var tarea = _tareasRepository.BuscarTareaPorID(id);
        if (tarea == null)
        {
            _logger.LogWarning($"No se encontró la tarea con ID {id} para eliminar.");
            return NotFound("No se encontró la tarea.");
        }

        int idTablero = tarea.IdTablero; // Suponiendo que la tarea tiene un IdTablero

        bool eliminado = _tareasRepository.Delete(id);

        if (eliminado)
        {
            _logger.LogInformation($"Tarea con ID {id} eliminada correctamente.");

            // Redirigir a los detalles del tablero específico
            return RedirectToAction("DetallesTablero", "Tableros", new { id = idTablero });
        }
        else
        {
            _logger.LogWarning($"No se encontró la tarea con ID {id} para eliminar.");
            return NotFound("No se encontró la tarea.");
        }
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error al eliminar la tarea con ID {id}");
        return StatusCode(500, "No se pudo eliminar la tarea.");
    }
}


    [HttpPost]
    [Route("GuardarTarea")]
    public IActionResult GuardarTarea([FromBody] AltaTareaViewModel tarea_vm)
    {
      if (!ModelState.IsValid)
      {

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

        return Ok(new { id = nuevaTarea.Id });
      }
      catch (Exception ex)
      {

        return StatusCode(500, new { error = "Error interno al guardar la tarea: " + ex.Message });
      }
    }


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

        return Ok(new { message = "Tarea asignada correctamente." });
      }
      catch (Exception ex)
      {
        return BadRequest(new { message = "Error al asignar la tarea: " + ex.Message });
      }
    }

    [HttpPut]
    [Route("ModificarTarea")]
    public IActionResult ModificarTarea([FromBody] ModificarTareaViewModel tareaVm)
    {
      if (!ModelState.IsValid)
      {
        _logger.LogWarning("Intento de modificar tarea con datos inválidos: {@TareaVm}", tareaVm);
        return BadRequest(new { mensaje = "Datos inválidos." });
      }

      try
      {
        _logger.LogInformation("Modificando tarea con ID {Id}", tareaVm.Id);

        var tarea = new Tarea(tareaVm);
        _tareasRepository.ModificarTarea(tareaVm.Id, tarea);

        _logger.LogInformation("Tarea con ID {Id} modificada con éxito.", tareaVm.Id);
        return Ok(new { mensaje = "Tarea modificada con éxito." });
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error al modificar la tarea con ID {Id}", tareaVm.Id);
        return StatusCode(500, new { mensaje = $"Error interno: {ex.Message}" });
      }
    }




  }

}
