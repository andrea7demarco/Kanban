using Models;
public interface IUsuariosRepository
{
    public bool CrearUsuario(Usuario usuario);
    public List<Usuario> GetUsuarios();
}