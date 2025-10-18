using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Inventarios;

namespace CazuelaChapina.Api.Dtos.Inventario
{
    public class InventarioCreateDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no debe exceder los 100 caracteres.")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        public Categorias Categoria { get; set; }

        public Unidades Unidad { get; set; }

        [Required(ErrorMessage = "El stock actual es obligatorio.")]
        [Range(0, double.MaxValue, ErrorMessage = "El stock debe ser mayor o igual a 0.")]
        public decimal StockActual { get; set; }

        [Required(ErrorMessage = "El costo promedio es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El costo promedio debe ser mayor a 0.")]
        public decimal CostoPromedio { get; set; }

        [Required(ErrorMessage = "La sucursal es obligatoria.")]
        public int SucursalId { get; set; }
    }

    public class InventarioResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public Categorias Categoria { get; set; }
        public Unidades Unidad { get; set; }
        public decimal StockActual { get; set; }
        public decimal CostoPromedio { get; set; }
        public string Sucursal { get; set; } = null!;
    }

    public class InventarioMovimientoDto
    {
        [Required(ErrorMessage = "El inventario es obligatorio.")]
        public int InventarioId { get; set; }

        [Required(ErrorMessage = "El tipo de movimiento es obligatorio.")]
        public TipoMovimiento Tipo { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public decimal Cantidad { get; set; }

        [StringLength(200, ErrorMessage = "La observación no debe exceder los 200 caracteres.")]
        public string? Observacion { get; set; }

        public int? UsuarioId { get; set; }
    }
}
