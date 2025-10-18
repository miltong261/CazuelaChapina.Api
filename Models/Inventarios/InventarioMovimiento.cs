using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Usuarios;
using CazuelaChapina.Api.Models.Sucursales;

namespace CazuelaChapina.Api.Models.Inventarios
{
    public enum TipoMovimiento { Entrada, Salida, Merma }

    public class InventarioMovimiento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int InventarioId { get; set; }
        public Inventario Inventario { get; set; } = null!;

        [Required]
        public TipoMovimiento Tipo { get; set; }

        [Required]
        public decimal Cantidad { get; set; }

        public string? Observacion { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
    }
}
