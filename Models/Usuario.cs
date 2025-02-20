using ViewModelsUsuarios;

namespace Models;
public class Usuario
{
    public int Id { get; set; }
    public string? NombreDeUsuario { get; set; }
    public string? Password { get; set; }
    public RolUsuario Rol { get; set; }

    public Usuario()
    {
        
    }

    public Usuario(AltaUsuarioViewModel usuario_vm)
    {
        NombreDeUsuario = usuario_vm.NombreDeUsuario;
        Password = usuario_vm.Password;
        Rol = usuario_vm.Rol;
    }

    public Usuario(ModificarUsuarioViewModel usuario_vm)
    {
        Id = usuario_vm.Id;
        NombreDeUsuario = usuario_vm.NombreDeUsuario;
        Password = usuario_vm.Password;
        Rol = usuario_vm.Rol;
    }
}