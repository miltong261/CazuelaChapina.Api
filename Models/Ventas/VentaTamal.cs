using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Productos;

namespace CazuelaChapina.Api.Models.Ventas
{
    public class VentaTamal
    {
        [Required]
        public int VentaId { get; set; }
        public Venta? Venta { get; set; }

        [Required]
        public int TamalId { get; set; }
        public Tamal? Tamal { get; set; }

        [Required]
        public PresentacionTamal Presentacion { get; set; } = PresentacionTamal.Unidad;

        [Required]
        public int Cantidad { get; set; } = 1;

        [Required]
        public decimal Precio { get; set; }
    }
}
