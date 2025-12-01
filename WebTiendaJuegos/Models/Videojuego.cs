using System.ComponentModel.DataAnnotations;

namespace WebTiendaJuegos
{
    public class Videojuego
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [Required]
        public string Genero { get; set; }

        [Range(1, 200, ErrorMessage = "El precio debe estar entre 1 y 200 dólares")]
        public decimal Precio { get; set; }

        [Range(1, 10, ErrorMessage = "La calificación es de 1 a 10")]
        public int Calificacion { get; set; }
    }
}