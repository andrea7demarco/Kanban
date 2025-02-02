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
public Tarea CrearTarea(Tarea tarea)
{
    string query = "INSERT INTO Tarea (id_tablero, nombre, estado, descripcion, color, id_usuario_asignado) " +
                   "VALUES (@id_tablero, @nombre, @estado, @descripcion, @color, @id_usuario_asignado);";

    using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
    {
        conexion.Open();
        using (SqliteCommand command = new SqliteCommand(query, conexion))
        {
            command.Parameters.Add(new SqliteParameter("@id_tablero", tarea.IdTablero));
            command.Parameters.Add(new SqliteParameter("@nombre", tarea.Nombre));
            command.Parameters.Add(new SqliteParameter("@estado", (int)tarea.Estado));
            command.Parameters.Add(new SqliteParameter("@descripcion", tarea.Descripcion));

            if (!string.IsNullOrEmpty(tarea.Color))
            {
                command.Parameters.Add(new SqliteParameter("@color", tarea.Color));
            }
            else
            {
                command.Parameters.Add(new SqliteParameter("@color", DBNull.Value));
            }

            if (tarea.IdUsuarioAsignado.HasValue)
            {
                command.Parameters.Add(new SqliteParameter("@id_usuario_asignado", tarea.IdUsuarioAsignado.Value));
            }
            else
            {
                command.Parameters.Add(new SqliteParameter("@id_usuario_asignado", DBNull.Value));
            }

            int nuevoId = Convert.ToInt32(command.ExecuteScalar());

            return new Tarea
            {
                Id = nuevoId,
                IdTablero = tarea.IdTablero,
                Nombre = tarea.Nombre,
                Estado = tarea.Estado,
                Descripcion = tarea.Descripcion,
                Color = tarea.Color,
                IdUsuarioAsignado = tarea.IdUsuarioAsignado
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
            tarea.IdUsuarioAsignado = reader["id_usuario_asignado"] != DBNull.Value ? Convert.ToInt32(reader["id_usuario_asignado"]) : (int?)null;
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
