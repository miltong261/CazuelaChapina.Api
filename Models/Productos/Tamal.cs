using System.ComponentModel.DataAnnotations;

namespace CazuelaChapina.Api.Models.Productos
{
    public class Tamal : Producto
    {
        [Required]
        public TipoMasa Masa { get; set; }

        [Required]
        public TipoRelleno Relleno { get; set; }

        [Required]
        public TipoEnvoltura Envoltura { get; set; }

        [Required]
        public NivelPicante Picante { get; set; }

        [Required]
        public decimal PrecioUnidad { get; set; }

        [Required]
        public decimal PrecioMediaDocena { get; set; }

        [Required]
        public decimal PrecioDocena { get; set; }
    }
}
