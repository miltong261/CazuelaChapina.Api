using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Productos;

namespace CazuelaChapina.Api.Models.Ventas
{
    public class VentaCombo
    {
        [Required]
        public int VentaId { get; set; }
        public Venta? Venta { get; set; }

        [Required]
        public int ComboId { get; set; }
        public Combo? Combo { get; set; }

        [Required]
        public int Cantidad { get; set; } = 1;

        [Required]
        public decimal Precio { get; set; }
    }
}
