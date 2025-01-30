using Models;
public interface ITablerosRepository
{
    List<Tablero> GetTableros();
    Tablero CrearTablero(Tablero tablero);
    void Delete(int id_buscado);
    Tablero BuscaTableroPorID(int id);
    void ModificarTablero(int id, Tablero tablero);
    List<Tablero> GetTablerosPorUsuario(int idUsuario);

}