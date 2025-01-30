using Models;
using Microsoft.Data.Sqlite;

public class TareasRepository : ITareasRepository
{
    private readonly string _cadenaDeConexion;

    public TareasRepository(string cadenaDeConexion)
    {
        _cadenaDeConexion = cadenaDeConexion;
    }
    //● Listar todas las tareas de un tablero específico. (recibe un idTablero, devuelve un list
    //de tareas)
    public List<Tarea> GetTareas(int idTablero)
    {
        List<Tarea> lista_tareas = new List<Tarea>();


        using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
        {
            string query = "SELECT * FROM Tarea WHERE @idTablero = id_talero";

            SqliteCommand command = new SqliteCommand(query, conexion);
            conexion.Open();
            SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Tarea tarea = new Tarea();
                tarea.Id = Convert.ToInt32(reader["id"]);
                tarea.IdTablero = Convert.ToInt32(reader["id_tablero"]);
                tarea.IdUsuarioAsignado = Convert.ToInt32(reader["id_usuario_asignado"]);
                tarea.Nombre = reader["nombre"].ToString();
                tarea.Estado = (EstadoTarea)Convert.ToInt32(reader["estado"]);
                tarea.Descripcion = reader["descripcion"].ToString();
                tarea.Color = reader["color"].ToString();
                lista_tareas.Add(tarea);
            }
            conexion.Close();
        }
        return lista_tareas;
    }

    public Tablero? GetTableroPorUsuario(int idUsuario)
    {
        Tablero? tablero = null;

        using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
        {
            string query = "SELECT * FROM Tablero WHERE id_usuario_propietario = @IdUsuario";

            SqliteCommand command = new SqliteCommand(query, conexion);
            command.Parameters.AddWithValue("@IdUsuario", idUsuario);
            conexion.Open();

            SqliteDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                tablero = new Tablero
                {
                    Id = Convert.ToInt32(reader["id"]),
                    IdUsuarioPropietario = Convert.ToInt32(reader["id_usuario_propietario"]),
                    Nombre = reader["nombre"].ToString(),
                    Descripcion = reader["descripcion"].ToString()
                };
            }

            conexion.Close();
        }

        return tablero;
    }

    public void Delete(int id_buscado)
    {
        using (var connection = new SqliteConnection(_cadenaDeConexion))
        {
            connection.Open();
            string query = "DELETE FROM Tarea WHERE id = @id_buscado";
            using (var command = new SqliteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id_buscado", id_buscado);
                command.ExecuteNonQuery();
            }
            connection.Close();
        }
    }








}
