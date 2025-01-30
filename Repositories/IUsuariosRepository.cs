using Models;
public interface IUsuariosRepository
{
    public bool CrearUsuario(Usuario usuario);
    public List<Usuario> GetUsuarios();
    public void Delete(int id_buscado);
    public Usuario BuscaUsuarioPorID(int id);
    public void ModificarUsuario(int id, Usuario usuario);

}