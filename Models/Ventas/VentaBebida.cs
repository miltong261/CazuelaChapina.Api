using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Productos;

namespace CazuelaChapina.Api.Models.Ventas
{
    public class VentaBebida
    {
        [Required]
        public int VentaId { get; set; }
        public Venta? Venta { get; set; }

        [Required]
        public int BebidaId { get; set; }
        public Bebida? Bebida { get; set; }

        [Required]
        public PresentacionBebida Presentacion { get; set; } = PresentacionBebida.Vaso12Oz;

        [Required]
        public int Cantidad { get; set; } = 1;

        [Required]
        public decimal Precio { get; set; }
    }
}
