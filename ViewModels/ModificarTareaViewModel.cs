using Models;
namespace ViewModels
{
    public class ModificarTareaViewModel
    {
    public string? Nombre {get; set;}
    public string? Descripcion {get; set;}
    public string? Color {get;set;}
    public int? IdUsuarioAsignado {get;set;}
    public EstadoTarea Estado {get;set;}


    }
}
