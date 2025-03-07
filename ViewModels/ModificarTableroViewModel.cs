using Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace ViewModels
{
    public class ModificarTableroViewModel
    {
        [Required]
        public int Id { get; set; }

        [MaxLength(50)]
        public string Descripcion { get; set; }

        [MaxLength(50)]
        public string Nombre { get; set; }

         public ModificarTableroViewModel()
        {
        }

        public ModificarTableroViewModel(Tablero tablero)
        {
            Descripcion = tablero.Descripcion;
            Nombre = tablero.Nombre;
            Id = tablero.Id;
        }

    }



}

