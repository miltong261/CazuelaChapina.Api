using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Ventas;
using CazuelaChapina.Api.Models.Productos;

namespace CazuelaChapina.Api.Dtos.Ventas
{
    public class VentaBebidaDto
    {
        [Required(ErrorMessage = "El identificador de la bebida es obligatorio.")]
        public int BebidaId { get; set; }

        [Required(ErrorMessage = "El tipo de presentación es obligatorio.")]
        [EnumDataType(typeof(PresentacionBebida), ErrorMessage = "Tipo de presentación inválido.")]
        public PresentacionBebida Presentacion { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Precio { get; set; }
    }

    public class VentaBebidaResponseDto
    {
        public int BebidaId { get; set; }
        public string Nombre { get; set; } = null!;
        public PresentacionBebida Presentacion { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }
}
