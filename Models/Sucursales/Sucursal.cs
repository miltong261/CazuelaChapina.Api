using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Ventas;
using CazuelaChapina.Api.Models.Usuarios;
using CazuelaChapina.Api.Models.Inventarios;

namespace CazuelaChapina.Api.Models.Sucursales
{
    public class Sucursal
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = null!;

        [MaxLength(200)]
        public string? Direccion { get; set; }

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [Required]
        public bool Activo { get; set; } = true;

        public List<Venta> Ventas { get; set; } = new();
        public List<Usuario> Usuarios { get; set; } = new();
        public List<Inventario> Inventarios { get; set; } = new();

        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
    }
}
