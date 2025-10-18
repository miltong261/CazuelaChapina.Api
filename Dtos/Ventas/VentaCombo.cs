using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Dtos.Productos;

namespace CazuelaChapina.Api.Dtos.Ventas
{
    public class VentaComboDto
    {
        [Required(ErrorMessage = "El identificador del combo es obligatorio.")]
        public int ComboId { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Precio { get; set; }
    }

    public class VentaComboResponseDto
    {
        public int ComboId { get; set; }
        public string Nombre { get; set; } = null!;
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }

        public List<VentaTamalResponseDto> Tamales { get; set; } = new();
        public List<VentaBebidaResponseDto> Bebidas { get; set; } = new();
    }
}
