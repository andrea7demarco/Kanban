using Models;

namespace ViewModels
{
    public class ListarTareasViewModel
    {
        public Tablero Tablero {get; set;} = new Tablero();
        public List<Tarea> Tareas {get; set;} = new List<Tarea>();
        public Tarea Tarea {get;set;} = new Tarea();
        public List<Usuario> Usuarios {get;set;} = new List<Usuario>();
        public Usuario Usuario {get; set;} = new Usuario();

    }   
}
