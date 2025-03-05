using Models;
public interface ITareasRepository
{
    List<Tarea> GetTareas(int idTablero);
    bool Delete(int id_buscado);
    Tarea CrearTarea(Tarea tarea);
    void AsignarUsuarioATarea(int? idUsuario, int idTarea); //puede haber un usuario nulo
    Tarea BuscarTareaPorID(int id);
    void ModificarTarea(int id, Tarea tarea);
}