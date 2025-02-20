using Models;
using ViewModelsTareas;

    public class ModificarTareaViewModel
    {
        public int Id {get;set;}
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? Color { get; set; }
        public int? IdUsuarioAsignado { get; set; }
        public EstadoTarea Estado { get; set; }


        public ModificarTareaViewModel(Tarea tarea)
        {
            Id = tarea.Id;
            Nombre = tarea.Nombre;
            Descripcion = tarea.Descripcion;
            Color = tarea.Color;
            IdUsuarioAsignado = tarea.IdUsuarioAsignado;
            Estado = tarea.Estado;
        }

    }




