using Models;
using Microsoft.Data.Sqlite;

public class TablerosRepository : ITablerosRepository
{
    private readonly string _cadenaDeConexion;

    public TablerosRepository(string cadenaDeConexion)
    {
        _cadenaDeConexion = cadenaDeConexion;
    }

    public List<Tablero> GetTableros()
    {
        List<Tablero> lista_tableros = new List<Tablero>();


        using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
        {
            string query = "SELECT * FROM Tablero";

            SqliteCommand command = new SqliteCommand(query, conexion);
            conexion.Open();
            SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Tablero tablero = new Tablero();
                tablero.Id = Convert.ToInt32(reader["id"]);
                tablero.IdUsuarioPropietario = Convert.ToInt32(reader["id_usuario_propietario"]);
                tablero.Nombre = reader["nombre"].ToString();
                tablero.Descripcion = reader["descripcion"].ToString();
                lista_tableros.Add(tablero);
            }
            conexion.Close();
        }
        return lista_tableros;
    }

    public Tablero CrearTablero(Tablero tablero)
    {
        string query = "INSERT INTO Tablero(id_usuario_propietario, nombre, descripcion) " +
                       "VALUES (@id_usuario_propietario, @nombre, @descripcion);";

        using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
        {
            conexion.Open();
            using (SqliteCommand command = new SqliteCommand(query, conexion))
            {
                command.Parameters.Add(new SqliteParameter("@id_usuario_propietario", tablero.IdUsuarioPropietario));
                command.Parameters.Add(new SqliteParameter("@nombre", tablero.Nombre));
                command.Parameters.Add(new SqliteParameter("@descripcion", tablero.Descripcion));
                command.ExecuteNonQuery();
                conexion.Close();
                return new Tablero
                {
                    IdUsuarioPropietario = tablero.IdUsuarioPropietario,
                    Nombre = tablero.Nombre,
                    Descripcion = tablero.Descripcion
                };
            }
        }
    }

    public void Delete(int id_buscado)
    {
        using (var connection = new SqliteConnection(_cadenaDeConexion))
        {
            connection.Open();
            string query = "DELETE FROM Tablero WHERE id = @id_buscado  "; // solo se puede eliminar si no tiene tareas cargadas AGREGAR ESO
            using (var command = new SqliteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id_buscado", id_buscado);
                var rowsAffected = command.ExecuteNonQuery();
                Console.WriteLine($"Filas afectadas: {rowsAffected}");
            }
            connection.Close();
        }
    }

    public Tablero BuscaTableroPorID(int id)
    {
        Tablero tablero = null;
        using (SqliteConnection connection = new SqliteConnection(_cadenaDeConexion))
        {
            string query = "SELECT * FROM Tablero WHERE id = @id";
            connection.Open();
            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using (SqliteDataReader reader = command.ExecuteReader())
            {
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

            }
        }
        return tablero ?? throw new Exception("Usuario no encontrado");
    }


    public void ModificarTablero(int id, Tablero tablero)
    {
        using (SqliteConnection connection = new SqliteConnection(_cadenaDeConexion))
        {
            //hacer la query para modificar tablero
            string query = "UPDATE Tablero SET id_usuario_propietario = @id_usuario_propietario, nombre = @nombre, descripcion = @descripcion WHERE id = @id";
            connection.Open();
            var command = new SqliteCommand(query, connection);
            command.Parameters.Add(new SqliteParameter("@id", tablero.Id));
            command.Parameters.Add(new SqliteParameter("@id_usuario_propietario", tablero.IdUsuarioPropietario));
            command.Parameters.Add(new SqliteParameter("@nombre", tablero.Nombre));
            command.Parameters.Add(new SqliteParameter("@descripcion", tablero.Descripcion));
            command.ExecuteNonQuery();
            connection.Close();
        }
    }

    public List<Tablero> GetTablerosPorUsuario(int idUsuario)
    {
        List<Tablero> lista_tableros = new List<Tablero>();

        using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
        {
            string query = "SELECT * FROM Tablero WHERE id_usuario_propietario = @IdUsuario";

            SqliteCommand command = new SqliteCommand(query, conexion);
            command.Parameters.AddWithValue("@IdUsuario", idUsuario);
            conexion.Open();

            SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Tablero tablero = new Tablero
                {
                    Id = Convert.ToInt32(reader["id"]),
                    IdUsuarioPropietario = Convert.ToInt32(reader["id_usuario_propietario"]),
                    Nombre = reader["nombre"].ToString(),
                    Descripcion = reader["descripcion"].ToString()
                };
                lista_tableros.Add(tablero);
            }

            conexion.Close();
        }

        return lista_tableros;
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





}
