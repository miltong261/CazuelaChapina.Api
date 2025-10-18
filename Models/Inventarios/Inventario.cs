using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Sucursales;
using System.Collections.Generic;

namespace CazuelaChapina.Api.Models.Inventarios
{
    public enum Categorias { MateriaPrima, Empaques, Combustibles }
    public enum Unidades { Libras, kilogramos, Gramos, Unidad, Docena, Litros, Galones }

    public class Inventario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public Categorias Categoria { get; set; }

        public Unidades Unidad { get; set; }

        [Required]
        public int SucursalId { get; set; }
        public Sucursal Sucursal { get; set; } = null!;

        [Required]
        public decimal StockActual { get; set; }

        [Required]
        public decimal CostoPromedio { get; set; }

        public List<InventarioMovimiento> Movimientos { get; set; } = new();

        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
    }
}
