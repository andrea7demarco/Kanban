using Models;
using Microsoft.Data.Sqlite;

/*Repositorio de Usuarios:
Crear un repositorio llamado UsuarioRepository para gestionar todas las
operaciones relacionadas con usuarios. Este repositorio debe incluir métodos para:
● Crear un nuevo usuario. (recibe un objeto Usuario)
● Modificar un usuario existente. (recibe un Id y un objeto Usuario)
● Listar todos los usuarios registrados. (devuelve un List de Usuarios)
● Obtener detalles de un usuario por su ID. (recibe un Id y devuelve un Usuario)
● Eliminar un usuario por ID (solo si el usuario no esta relacionado a ninguna tarea y/o
tablero)
● Cambio de Password
*/

public class UsuariosRepository : IUsuariosRepository
{
    private readonly string _cadenaDeConexion;

    public UsuariosRepository(string cadenaDeConexion)
    {
        _cadenaDeConexion = cadenaDeConexion;
    }
    public bool CrearUsuario(Usuario usuario)
    {
        using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
        {
            conexion.Open();

            string checkQuery = "SELECT COUNT(*) FROM Usuario WHERE nombre_de_usuario = @nombre_de_usuario";
            using (SqliteCommand checkCommand = new SqliteCommand(checkQuery, conexion))
            {
                checkCommand.Parameters.AddWithValue("@nombre_de_usuario", usuario.NombreDeUsuario);
                int count = Convert.ToInt32(checkCommand.ExecuteScalar());
                if (count > 0)
                {
                    return false;
                }
            }

            string insertQuery = "INSERT INTO Usuario(nombre_de_usuario, password, rolusuario) VALUES (@nombre_de_usuario, @password, @rolusuario)";
            using (SqliteCommand insertCommand = new SqliteCommand(insertQuery, conexion))
            {
                insertCommand.Parameters.AddWithValue("@nombre_de_usuario", usuario.NombreDeUsuario);
                insertCommand.Parameters.AddWithValue("@password", usuario.Password);
                insertCommand.Parameters.AddWithValue("@rolusuario", usuario.Rol);

                int cantidad_filas = insertCommand.ExecuteNonQuery();
                return cantidad_filas > 0;
            }
        }
    }

    public List<Usuario> GetUsuarios()
    {
        List<Usuario> lista_usuarios = new List<Usuario>();


        using (SqliteConnection conexion = new SqliteConnection(_cadenaDeConexion))
        {
            string query = "SELECT * FROM Usuario";

            SqliteCommand command = new SqliteCommand(query, conexion);
            conexion.Open();
            SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Usuario usuario = new Usuario();
                usuario.Id = Convert.ToInt32(reader["id"]);
                usuario.NombreDeUsuario = reader["nombre_de_usuario"].ToString();
                usuario.Password = reader["password"].ToString();
                usuario.Rol = (RolUsuario)Convert.ToInt32(reader["rolusuario"]);
                lista_usuarios.Add(usuario);
            }
            conexion.Close();
        }
        return lista_usuarios;
    }
    public bool Delete(int id_buscado)
    {
        using (var connection = new SqliteConnection(_cadenaDeConexion))
        {
            connection.Open();

            string checkQuery = "SELECT COUNT(*) FROM Tarea WHERE id_usuario_asignado = @id_buscado";
            using (var checkCommand = new SqliteCommand(checkQuery, connection))
            {
                checkCommand.Parameters.AddWithValue("@id_buscado", id_buscado);
                int tareasCount = Convert.ToInt32(checkCommand.ExecuteScalar());

                if (tareasCount > 0)
                {
                    Console.WriteLine("No se puede eliminar el usuario porque tiene tareas asociadas.");
                    return false;
                }
            }
            // Eliminar el usuario si no tiene tareas asociadas
            string deleteQuery = "DELETE FROM Usuario WHERE id = @id_buscado";
            using (var deleteCommand = new SqliteCommand(deleteQuery, connection))
            {
                deleteCommand.Parameters.AddWithValue("@id_buscado", id_buscado);
                int rowsAffected = deleteCommand.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    Console.WriteLine($"Filas afectadas: {rowsAffected}");
                    return true;
                }
                else
                {
                    Console.WriteLine("No se encontró el usuario para eliminar.");
                    return false;
                }
            }
        }
    }


    public Usuario BuscaUsuarioPorID(int id)
    {
        Usuario usuario = null;
        using (SqliteConnection connection = new SqliteConnection(_cadenaDeConexion))
        {
            string query = "SELECT * FROM Usuario WHERE id = @id";
            connection.Open();
            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using (SqliteDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    usuario = new Usuario
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        NombreDeUsuario = reader["nombre_de_usuario"].ToString(),
                        Password = reader["password"].ToString(),
                        Rol = (RolUsuario)Convert.ToInt32(reader["rolusuario"])
                    };
                }

            }
        }
        return usuario ?? throw new Exception("Usuario no encontrado");
    }

    public bool ModificarUsuario(int id, Usuario usuario)
    {
        using (SqliteConnection connection = new SqliteConnection(_cadenaDeConexion))
        {
            connection.Open();

            // Verifica si el nombre de usuario ya está en uso 
            string checkQuery = "SELECT COUNT(*) FROM Usuario WHERE nombre_de_usuario = @nombre_de_usuario AND id != @id";
            using (SqliteCommand checkCommand = new SqliteCommand(checkQuery, connection))
            {
                checkCommand.Parameters.AddWithValue("@nombre_de_usuario", usuario.NombreDeUsuario);
                checkCommand.Parameters.AddWithValue("@id", id);

                int count = Convert.ToInt32(checkCommand.ExecuteScalar());
                if (count > 0)
                {

                    return false;
                }
            }

            string updateQuery = @"UPDATE Usuario SET nombre_de_usuario = @nombre_de_usuario, password = @password, rolusuario = @rolusuario WHERE id = @id";
            using (SqliteCommand command = new SqliteCommand(updateQuery, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@nombre_de_usuario", usuario.NombreDeUsuario);
                command.Parameters.AddWithValue("@password", usuario.Password);
                command.Parameters.AddWithValue("@rolusuario", usuario.Rol);

                int cantidad_filas = command.ExecuteNonQuery();
                return cantidad_filas > 0;
            }
        }
    }


    public Usuario ObtenerUsuario(string userName, string password)
    {
        using (var connection = new SqliteConnection(_cadenaDeConexion))
        {
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"SELECT * 
                                    FROM Usuario
                                    WHERE nombre_de_usuario = @username AND password = @password";


            command.Parameters.AddWithValue("@username", userName);
            command.Parameters.AddWithValue("@password", password);

            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new Usuario
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        NombreDeUsuario = reader["nombre_de_usuario"].ToString(),
                        Password = reader["password"].ToString(),
                        Rol = (RolUsuario)Convert.ToInt32(reader["rolusuario"])
                    };
                }
            }
        }

        return null;
    }
}
