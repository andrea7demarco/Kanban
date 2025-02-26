using System.Text.Json.Serialization;
using ViewModelsTareas;

namespace Models;
public class Tarea
{
    public int Id { get; set; }
    public int IdTablero { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public string? Color { get; set; }
    public int? IdUsuarioAsignado { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public EstadoTarea Estado { get; set; }

    public Tarea()
    {

    }

    public Tarea(AltaTareaViewModel tarea_vm)
    {
        Nombre = tarea_vm.Nombre;
        Descripcion = tarea_vm.Descripcion;
        Color = tarea_vm.Color;
        Estado = tarea_vm.Estado;
        IdUsuarioAsignado = tarea_vm.IdUsuarioAsignado;
        IdTablero = tarea_vm.IdTablero;
    }

    public Tarea(ModificarTareaViewModel tarea_vm)
    {
        Id = tarea_vm.Id;
        Nombre = tarea_vm.Nombre;
        Descripcion = tarea_vm.Descripcion;
        Color = tarea_vm.Color;
        IdUsuarioAsignado = tarea_vm.IdUsuarioAsignado;
        Estado = tarea_vm.Estado;
    }
}