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
