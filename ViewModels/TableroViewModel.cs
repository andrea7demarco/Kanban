using Models;

namespace ViewModels
{
    public class TableroViewModel
    {
        public Tablero Tablero {get; set;} = new Tablero();
        public List<Tarea> Tareas {get; set;} = new List<Tarea>();
    }
}
