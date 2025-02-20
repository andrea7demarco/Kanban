using Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace ViewModelsUsuarios
{

public class ModificarUsuarioViewModel
{

    public ModificarUsuarioViewModel()
    {

    }

    public int Id {get;set;}

    [Required(ErrorMessage = "El nombre es obligatorio")][MaxLength(50)][MinLength(3)]
    public string NombreDeUsuario {get;set;}

    [Required(ErrorMessage = "La contraseña es obligatoria")][MaxLength(50)][MinLength(8)]
    public string Password {get;set;}

    [Required(ErrorMessage = "El nombre es obligatorio")]
    public RolUsuario Rol {get;set;}

    public ModificarUsuarioViewModel(Usuario usuario)
    {
        Id = usuario.Id;
        NombreDeUsuario = usuario.NombreDeUsuario;
        Password = usuario.Password;
        Rol = usuario.Rol;

    }

}
}