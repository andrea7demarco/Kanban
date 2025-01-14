namespace Models;
public class Usuario
{
    public int Id {get; set;}
    public string? NombreDeUsuario {get;set;}
    public string? Password {get;set;}
    public RolUsuario Rol {get;set;}

}