using Models;
public interface ITareasRepository
{
    List<Tarea> GetTareas(int idTablero);
    Tablero GetTableroPorUsuario(int idUsuario);
    void Delete(int id_buscado);
}