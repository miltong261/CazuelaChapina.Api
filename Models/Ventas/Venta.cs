using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Usuarios;
using CazuelaChapina.Api.Models.Productos;
using CazuelaChapina.Api.Models.Sucursales;

namespace CazuelaChapina.Api.Models.Ventas
{
    public enum TipoVenta { Local, Envio, Mesa }
    public enum TipoPago { Tarjeta, Efectivo }

    public class Venta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        [Required]
        public TipoVenta Tipo { get; set; } = TipoVenta.Local;

        [Required]
        public TipoPago Pago { get; set; } = TipoPago.Efectivo;

        [Required, MaxLength(100)]
        public string ClienteNombre { get; set; } = null!;

        [MaxLength(20)]
        public string? ClienteTelefono { get; set; }

        [MaxLength(200)]
        public string? ClienteDireccion { get; set; }

        [Required]
        public decimal Total { get; set; }

        [Required]
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public int? UsuarioModificacionId { get; set; }
        public Usuario? UsuarioModificacion { get; set; }

        [Required]
        public int SucursalId { get; set; }
        public Sucursal? Sucursal { get; set; }

        public List<VentaTamal> VentaTamales { get; set; } = new();
        public List<VentaBebida> VentaBebidas { get; set; } = new();
        public List<VentaCombo> VentaCombos { get; set; } = new();

        [MaxLength(20)]
        public string? Mesa { get; set; }

        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
    }
}
