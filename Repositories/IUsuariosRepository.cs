using Models;
public interface IUsuariosRepository
{
    bool CrearUsuario(Usuario usuario);
    List<Usuario> GetUsuarios();
    void Delete(int id_buscado);
    Usuario BuscaUsuarioPorID(int id);
    void ModificarUsuario(int id, Usuario usuario);
    Usuario ObtenerUsuario(string userName, string password);



}