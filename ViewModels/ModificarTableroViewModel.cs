using Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace ViewModels
{
    public class ModificarTableroViewModel
    {

        public ModificarTableroViewModel()
        {
            Usuarios = new List<Usuario>();

        }

        [Required]
        public int IdUsuarioPropietario { get; set; }
        [Required]
        public int Id { get; set; }

        [MaxLength(50)]
        public string Descripcion { get; set; }

        [MaxLength(50)]
        public string Nombre { get; set; }

        public List<Usuario> Usuarios { get; set; }

        public ModificarTableroViewModel(Tablero tablero)
        {
            Descripcion = tablero.Descripcion;
            Nombre = tablero.Nombre;
            Id = tablero.Id;
        }

    }



}

