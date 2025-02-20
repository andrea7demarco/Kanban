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

//manejar excepciones
public void Delete(int id_buscado)
{
    using (var connection = new SqliteConnection(_cadenaDeConexion))
    {
        connection.Open();
        string checkQuery = "SELECT COUNT(*) FROM Tareas WHERE id_tablero = @id_buscado";
        using (var checkCommand = new SqliteCommand(checkQuery, connection))
        {
            checkCommand.Parameters.AddWithValue("@id_buscado", id_buscado);
            int tareasCount = Convert.ToInt32(checkCommand.ExecuteScalar());

            if (tareasCount > 0)
            {
                Console.WriteLine("No se puede eliminar el tablero porque tiene tareas asociadas.");
                return;
            }
        }
        string deleteQuery = "DELETE FROM Tablero WHERE id = @id_buscado";
        using (var deleteCommand = new SqliteCommand(deleteQuery, connection))
        {
            deleteCommand.Parameters.AddWithValue("@id_buscado", id_buscado);
            var rowsAffected = deleteCommand.ExecuteNonQuery();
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

        return tablero ?? throw new Exception("Tablero no encontrado");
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


// ADMIN = trae todos los tableros
//OPERADOR = trae los tableros donde es propietario y donde tiene tareas asignadas

public List<Tablero> GetTablerosPorRol(int idUsuario, string rolUsuario)
{
    List<Tablero> lista_tableros = new List<Tablero>();

    // Convertir el rol de cadena a número
    int rol;
    if (rolUsuario == "Administrador")
    {
        rol = 1; // Administrador
    }
    else
    {
        rol = 2; // Operador
    }

    using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
    {
        string query = @"
            SELECT DISTINCT tb.id AS id_tablero, 
                tb.nombre, 
                tb.descripcion, 
                tb.id_usuario_propietario, 
                u.nombre_de_usuario
            FROM Tablero tb
            INNER JOIN Usuario u ON tb.id_usuario_propietario = u.id
            LEFT JOIN Tarea t ON tb.id = t.id_tablero
            WHERE 
                -- Si el usuario es Administrador, traer todos los tableros
                (@rol = 1)
                OR 
                -- Si el usuario es Operador, traer los tableros donde es propietario
                -- o tiene tareas asignadas
                (@rol = 2 AND 
                    (tb.id_usuario_propietario = @IdUsuario OR t.id_usuario_asignado = @IdUsuario));
        ";

        SqliteCommand command = new SqliteCommand(query, conexion);
        command.Parameters.AddWithValue("@IdUsuario", idUsuario); // ID del usuario
        command.Parameters.AddWithValue("@rol", rol); // Rol del usuario (1 o 2)

        conexion.Open();

        SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            Tablero tablero = new Tablero
            {
                Id = Convert.ToInt32(reader["id_tablero"]),
                Nombre = reader["nombre"].ToString(),
                Descripcion = reader["descripcion"].ToString(),
                IdUsuarioPropietario = Convert.ToInt32(reader["id_usuario_propietario"]),
            };
            lista_tableros.Add(tablero);
        }

        conexion.Close();
    }

    return lista_tableros;
}


}
