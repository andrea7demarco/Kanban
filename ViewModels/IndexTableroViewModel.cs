
using Models;
namespace ViewModels
{
    public class ListarTableroViewModel 
    {
        public int Id { get; set; }
        public int IdUsuarioPropietario { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string NombrePropietario { get; set; }
        public List<Tablero> Tableros { get; set; } = new List<Tablero>();
    }
}
