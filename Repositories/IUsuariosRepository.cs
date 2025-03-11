using Models;
public interface IUsuariosRepository
{
    bool CrearUsuario(Usuario usuario);
    List<Usuario> GetUsuarios();
    bool Delete(int id_buscado);
    Usuario BuscaUsuarioPorID(int id);
    bool ModificarUsuario(int id, Usuario usuario);
    Usuario ObtenerUsuario(string userName, string password);



}