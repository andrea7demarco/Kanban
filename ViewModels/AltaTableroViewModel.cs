using Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ViewModels
{
    public class AltaTableroViewModel
    {

        [Required]
        public int IdUsuarioPropietario { get; set; }  

        [Required(ErrorMessage = "La descripción es obligatoria")][MaxLength(50)]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")][MaxLength(50)]
        public string Nombre { get; set; }

        public List<Usuario> Usuarios { get; set; } = new List<Usuario>();

    }
}
