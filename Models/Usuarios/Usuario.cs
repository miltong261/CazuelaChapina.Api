using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Sucursales;
using CazuelaChapina.Api.Models.Inventarios;
using CazuelaChapina.Api.Models.Ventas;

namespace CazuelaChapina.Api.Models.Usuarios
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        public bool Activo { get; set; } = true;

        [Required]
        public int RolId { get; set; }
        public Rol? Rol { get; set; }

        [Required]
        public int SucursalId { get; set; }
        public Sucursal? Sucursal { get; set; }

        public List<Venta> Ventas { get; set; } = new();
        public List<InventarioMovimiento> Movimientos { get; set; } = new();

        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
    }
}
