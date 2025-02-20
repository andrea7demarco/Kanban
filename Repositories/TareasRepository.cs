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
            command.Parameters.Add(new SqliteParameter("@id", tarea.Id));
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

    //● Asignar Usuario a Tarea (recibe idUsuario y un idTarea)
public void AsignarUsuarioATarea(int? idUsuario, int idTarea)
{
    using (var connection = new SqliteConnection(_cadenaDeConexion))
    {
        connection.Open();

        var queryUpdate = "UPDATE Tarea SET id_usuario_asignado = @idUsuario WHERE Id = @idTarea";

        using (var commandUpdate = new SqliteCommand(queryUpdate, connection))
        {

            if (idUsuario.HasValue)
            {
                commandUpdate.Parameters.AddWithValue("@idUsuario", idUsuario.Value);
            }
            else
            {
                commandUpdate.Parameters.AddWithValue("@idUsuario", DBNull.Value);
            }

            commandUpdate.Parameters.AddWithValue("@idTarea", idTarea);

            try
            {
                int filasAfectadas = commandUpdate.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception($"No se encontró la tarea con ID {idTarea}.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al asignar usuario a la tarea: " + ex.Message);
            }
        }
    }
}



public Tarea BuscarTareaPorID(int id)
{
    Tarea tarea = null;
    using (SqliteConnection connection = new SqliteConnection(_cadenaDeConexion))
    {
        string query = "SELECT * FROM Tarea WHERE id = @id";
        connection.Open();
        var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@id", id);

        using (SqliteDataReader reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                tarea = new Tarea
                {
                    Id = Convert.ToInt32(reader["id"]),
                    IdTablero = Convert.ToInt32(reader["id_tablero"]),
                    Nombre = reader["nombre"].ToString(),
                    Descripcion = reader["descripcion"].ToString(),
                    Estado = (EstadoTarea)Convert.ToInt32(reader["estado"]),
                    Color = reader["color"].ToString(),
                    IdUsuarioAsignado = reader["id_usuario_asignado"] != DBNull.Value 
                        ? Convert.ToInt32(reader["id_usuario_asignado"]) 
                        : (int?)null
                };
            }
        }
    }
    return tarea ?? throw new Exception("Tarea no encontrada");
}


    public void ModificarTarea(int id, Tarea tarea)
    {
        using (SqliteConnection connection = new SqliteConnection(_cadenaDeConexion))
        {
            string query = @"UPDATE Tarea 
                SET 
                    nombre = @nombre, 
                    estado = @estado, 
                    descripcion = @descripcion, 
                    color = @color, 
                    id_usuario_asignado = @id_usuario_asignado
                WHERE id = @id";
            connection.Open();

            var command = new SqliteCommand(query, connection);
            command.Parameters.Add(new SqliteParameter("@id", tarea.Id));
            command.Parameters.Add(new SqliteParameter("@id_tablero", tarea.IdTablero));
            command.Parameters.Add(new SqliteParameter("@nombre", tarea.Nombre));
            command.Parameters.Add(new SqliteParameter("@descripcion", tarea.Descripcion));
            command.Parameters.Add(new SqliteParameter("@estado", tarea.Estado));
            command.Parameters.Add(new SqliteParameter("@color", tarea.Color));
            command.Parameters.Add(new SqliteParameter("@id_usuario_asignado", tarea.IdUsuarioAsignado));
            command.ExecuteNonQuery();
            connection.Close();
        }
    }
}