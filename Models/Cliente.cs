using System.ComponentModel.DataAnnotations;

namespace WebApp_Peluqueria.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "El telefono es obligatorio")]
        public string Telefono { get; set; }

        public string ?Observaciones { get; set; }

        public List<Tratamiento> Tratamientos { get; set; }
    }
}