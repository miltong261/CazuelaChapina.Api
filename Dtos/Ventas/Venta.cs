using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Ventas;

namespace CazuelaChapina.Api.Dtos.Ventas
{
    public class VentaCreateDto
    {
        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El nombre del cliente no debe exceder los 100 caracteres.")]
        public string ClienteNombre { get; set; } = null!;

        [MaxLength(20, ErrorMessage = "El teléfono no debe exceder los 20 caracteres.")]
        public string? ClienteTelefono { get; set; }

        [MaxLength(200, ErrorMessage = "La dirección no debe exceder los 200 caracteres.")]
        public string? ClienteDireccion { get; set; }

        [Required(ErrorMessage = "El usuario que registra la venta es obligatorio.")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "La sucursal es obligatoria.")]
        public int SucursalId { get; set; }

        [MaxLength(20, ErrorMessage = "El nombre de la mesa no debe exceder los 20 caracteres.")]
        public string? Mesa { get; set; }

        [Required(ErrorMessage = "El tipo de venta es obligatorio.")]
        [EnumDataType(typeof(TipoVenta), ErrorMessage = "Tipo de venta inválido.")]
        public TipoVenta Tipo { get; set; }

        [Required(ErrorMessage = "El tipo de pago es obligatorio.")]
        [EnumDataType(typeof(TipoPago), ErrorMessage = "Tipo de pago inválido.")]
        public TipoPago Pago { get; set; }

        [MinLength(0, ErrorMessage = "Debe incluir al menos una lista de productos, aunque esté vacía.")]
        public List<VentaTamalDto> Tamales { get; set; } = new();

        [MinLength(0, ErrorMessage = "Debe incluir al menos una lista de bebidas, aunque esté vacía.")]
        public List<VentaBebidaDto> Bebidas { get; set; } = new();

        [MinLength(0, ErrorMessage = "Debe incluir al menos una lista de combos, aunque esté vacía.")]
        public List<VentaComboDto> Combos { get; set; } = new();
    }

    public class VentaResponseDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public TipoVenta Tipo { get; set; }
        public TipoPago Pago { get; set; }
        public string ClienteNombre { get; set; } = null!;
        public string? ClienteTelefono { get; set; }
        public string? ClienteDireccion { get; set; }
        public decimal Total { get; set; }
        public string? Mesa { get; set; }

        public string? Usuario { get; set; } 
        public string? Sucursal { get; set; } 

        public List<VentaTamalResponseDto> Tamales { get; set; } = new();
        public List<VentaBebidaResponseDto> Bebidas { get; set; } = new();
        public List<VentaComboResponseDto> Combos { get; set; } = new();
    }
}
