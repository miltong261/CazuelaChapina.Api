using System.ComponentModel.DataAnnotations;

namespace CazuelaChapina.Api.Models.Productos
{
    public abstract class Producto
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = null!;

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        [Required]
        public bool Activo { get; set; } = true;

        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
    }
}
