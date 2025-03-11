using Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ViewModelsTareas
{
    public class AltaTareaViewModel
    {
        public AltaTareaViewModel()
        {
            Usuarios = new List<Usuario>();

        }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(50)]
        [MinLength(3)]
        public string? Nombre { get; set; }  

        [MaxLength(50)]
        public string? Descripcion { get; set; }
        [MaxLength(50)]
        public string? Color { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Required(ErrorMessage = "El estado es obligatorio")]
        public EstadoTarea Estado { get; set; }

        public List<Usuario> Usuarios { get; set; }

        public int? IdUsuarioAsignado { get; set; }

        public int IdTablero { get; set; }
 
    }
}
