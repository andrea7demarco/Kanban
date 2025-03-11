using Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ViewModelsUsuarios
{
    public class AltaUsuarioViewModel
    {
        public AltaUsuarioViewModel()
        {
        }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres.")]
        public string NombreDeUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(50)]
        public string Password { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio.")]
        public RolUsuario Rol { get; set; }
    }
}
