using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using proyecto.Controllers;
using ViewModels;
using ViewModelsTareas;


namespace mvc.Controllers
{
  [ApiController]
  [Route("[controller]")]
  public class TareasController : BaseController
  {
    private readonly ITareasRepository _tareasRepository;
    private readonly ITablerosRepository _tablerosRepository;
    private readonly ILogger<TareasController> _logger;

    public TareasController(ILogger<TareasController> logger, ITareasRepository tareasRepository, ITablerosRepository tablerosRepository)
    {
      _logger = logger;
      _tablerosRepository = tablerosRepository;
      _tareasRepository = tareasRepository;

    }

    [Route("Eliminar/{id}")]
    public IActionResult Eliminar(int id)
    {
      try
      {
        _logger.LogInformation($"Intentando eliminar la tarea con ID {id}");

        var userId = User.FindFirstValue("UserId");
        var userRole = User.FindFirstValue(ClaimTypes.Role);

        if (string.IsNullOrEmpty(userId))
        {
          _logger.LogWarning("Usuario no autenticado. Redirigiendo al login.");
          return RedirectToAction("Index", "Login");
        }

        var tarea = _tareasRepository.BuscarTareaPorID(id);
        if (tarea == null)
        {
          _logger.LogWarning($"No se encontró la tarea con ID {id} para eliminar.");
          return NotFound("No se encontró la tarea.");
        }

        int idTablero = tarea.IdTablero;

        var tablero = _tablerosRepository.BuscaTableroPorID(idTablero);
        if (tablero == null)
        {
          _logger.LogWarning($"No se encontró el tablero con ID {idTablero}.");
          return NotFound("No se encontró el tablero.");
        }
        if (userRole != "Administrador" && tablero.IdUsuarioPropietario != int.Parse(userId))
        {
          _logger.LogWarning($"Usuario con ID {userId} no tiene permisos para eliminar la tarea con ID {id}.");
          TempData["ErrorMessage"] = "No tienes permisos para eliminar esta tarea.";
          return RedirectToAction("DetallesTablero", "Tableros", new { id = idTablero });
        }

        bool eliminado = _tareasRepository.Delete(id);

        if (eliminado)
        {
          _logger.LogInformation($"Tarea con ID {id} eliminada correctamente.");
          return RedirectToAction("DetallesTablero", "Tableros", new { id = idTablero });
        }
        else
        {
          _logger.LogWarning($"No se pudo eliminar la tarea con ID {id}.");
          return NotFound("No se pudo eliminar la tarea.");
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

    /*comentar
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
    */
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

        var tarea = _tareasRepository.BuscarTareaPorID(tareaVm.Id);
        if (tarea == null)
        {
            _logger.LogWarning("No se encontró la tarea con ID {Id} para modificar.", tareaVm.Id);
            return NotFound(new { mensaje = "No se encontró la tarea." });
        }

        int idTablero = tarea.IdTablero;
        var userId = int.Parse(User.FindFirstValue("UserId"));

        var tablero = _tablerosRepository.BuscaTableroPorID(idTablero);
        if (tablero == null)
        {
            _logger.LogWarning("No se encontró el tablero con ID {IdTablero}.", idTablero);
            return NotFound(new { mensaje = "No se encontró el tablero." });
        }

        // Permisos de modificación
        if (User.IsInRole("Administrador") || tablero.IdUsuarioPropietario == userId)
        {
            // Admin y propietario del tablero pueden modificar todo
            tarea = new Tarea(tareaVm);
            _tareasRepository.ModificarTarea(tareaVm.Id, tarea);

            _logger.LogInformation("Tarea con ID {Id} modificada con éxito.", tareaVm.Id);
            return Ok(new { mensaje = "Tarea modificada con éxito." });
        }
        else if (User.IsInRole("Operador") && tarea.IdUsuarioAsignado == userId)
        {
            // Si el operador es el asignado, solo puede cambiar el estado
            tarea.Estado = tareaVm.Estado;
            _tareasRepository.ModificarTarea(tareaVm.Id, tarea);

            _logger.LogInformation("Estado de la tarea con ID {Id} actualizado con éxito.", tareaVm.Id);
            return Ok(new { mensaje = "Estado de la tarea actualizado con éxito." });
        }
        else
        {
            _logger.LogWarning("El usuario {UserId} no tiene permisos para modificar esta tarea.", userId);
            return Unauthorized(new { mensaje = "No tienes permisos para modificar esta tarea." });
        }
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error al modificar la tarea con ID {Id}", tareaVm.Id);
        return StatusCode(500, new { mensaje = $"Error interno: {ex.Message}" });
    }
}




  }

}
