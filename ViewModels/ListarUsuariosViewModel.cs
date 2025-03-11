
using Models;
namespace ViewModelsUsuarios
{
    public class ListarUsuariosViewModel 
    {
        public int Id {get;set;}
        public string NombreDeUsuario { get; set; }

        public RolUsuario Rol { get; set; }
        public List<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
