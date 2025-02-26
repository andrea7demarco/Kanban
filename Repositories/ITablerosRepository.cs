using Models;
public interface ITablerosRepository
{
    List<Tablero> GetTableros();
    Tablero CrearTablero(Tablero tablero);
    bool Delete(int id_buscado);
    Tablero BuscaTableroPorID(int id);
    void ModificarTablero(int id, Tablero tablero);
    List<Tablero> GetTablerosPorUsuario(int idUsuario);
    List<Tablero> GetTablerosPorRol(int idUsuario, string rol);
}