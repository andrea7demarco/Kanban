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
    public Tarea CrearTarea(int idTablero)
    {
        string query = "INSERT INTO Tarea (idTablero, nombre, estado, descripcion, color, id_usuario_asignado) " +
                       "VALUES (@idTablero, @nombre, @estado, @descripcion, @color, @idUsuarioAsignado); ";

        using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
        {
            conexion.Open();
            using (SqliteCommand command = new SqliteCommand(query, conexion))
            {
                string nombreDefault = "Nueva Tarea";
                string descripcionDefault = "Descripción pendiente...";
                EstadoTarea estadoDefault = EstadoTarea.ToDo;
                string colorDefault = "#fff9c4"; // Amarillo post-it
                int idUsuarioAsignado = 1;

                command.Parameters.AddWithValue("@idTablero", idTablero);
                command.Parameters.AddWithValue("@nombre", nombreDefault);
                command.Parameters.AddWithValue("@estado", estadoDefault);
                command.Parameters.AddWithValue("@descripcion", descripcionDefault);
                command.Parameters.AddWithValue("@color", colorDefault);
                command.Parameters.AddWithValue("@idUsuarioAsignado", idUsuarioAsignado);

                int nuevoId = Convert.ToInt32(command.ExecuteScalar());

                return new Tarea
                {
                    Id = nuevoId,
                    IdTablero = idTablero,
                    Nombre = nombreDefault,
                    Estado = estadoDefault,
                    Descripcion = descripcionDefault,
                    Color = colorDefault,
                    IdUsuarioAsignado = idUsuarioAsignado
                };
            }
        }
    }

    public List<Tarea> GetTareas(int idTablero)
    {
        List<Tarea> lista_tareas = new List<Tarea>();

        using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
        {
            string query = "SELECT * FROM Tarea WHERE id_tablero = @idTablero";
            SqliteCommand command = new SqliteCommand(query, conexion);
            command.Parameters.AddWithValue("@idTablero", idTablero);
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
