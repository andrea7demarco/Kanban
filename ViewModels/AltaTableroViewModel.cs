using Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ViewModels
{
    public class AltaTableroViewModel : TableroViewModel
    {
        public AltaTableroViewModel()
        {
            Usuarios = new List<Usuario>(); 

        }

        [Required]
        public int IdUsuarioPropietario { get; set; }  


        [MaxLength(50)]
        public string Descripcion { get; set; }

        [MaxLength(50)]
        public string Nombre { get; set; }

        public List<Usuario> Usuarios { get; set; }  
    }
}
