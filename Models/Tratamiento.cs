using Microsoft.EntityFrameworkCore;

namespace WebApp_Peluqueria.Models
{
    public class Tratamiento
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public string Tipo { get; set; } 

        public string Descripcion { get; set; } 

        [Precision(10, 2)]
        public decimal Precio { get; set; } 

        public DateTime Fecha { get; set; }

    }
}
