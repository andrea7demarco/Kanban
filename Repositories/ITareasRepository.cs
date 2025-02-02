using Models;
public interface ITareasRepository
{
    List<Tarea> GetTareas(int idTablero);
    void Delete(int id_buscado);
    Tarea CrearTarea(int idTablero);
}