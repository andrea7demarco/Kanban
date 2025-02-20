namespace Models;
using ViewModels;
public class Tablero
{
    public int Id { get; set; }
    public int IdUsuarioPropietario { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }

    public Tablero()
    {

    }

    public Tablero(AltaTableroViewModel tablero_vm)
    {
        Nombre = tablero_vm.Nombre;
        Descripcion = tablero_vm.Descripcion;

    }

    public Tablero(ModificarTableroViewModel tablero_vm)
    {
        Id = tablero_vm.Id;
        IdUsuarioPropietario = tablero_vm.IdUsuarioPropietario;
        Nombre = tablero_vm.Nombre;
        Descripcion = tablero_vm.Descripcion;
    }

}