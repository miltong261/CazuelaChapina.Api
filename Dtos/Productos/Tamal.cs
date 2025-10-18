using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Productos;

namespace CazuelaChapina.Api.Dtos.Productos
{
    public class TamalResponseDto : ProductoResponseDto
    {
        public TipoMasa Masa { get; set; }
        public TipoRelleno Relleno { get; set; }
        public TipoEnvoltura Envoltura { get; set; }
        public NivelPicante Picante { get; set; }
        public decimal PrecioUnidad { get; set; }
        public decimal PrecioMediaDocena { get; set; }
        public decimal PrecioDocena { get; set; }
    }

    public class TamalCreateDto : ProductoCreateDto
    {
        [Required(ErrorMessage = "El tipo de masa es obligatorio.")]
        [EnumDataType(typeof(TipoMasa), ErrorMessage = "Tipo de masa inválido.")]
        public TipoMasa Masa { get; set; }

        [Required(ErrorMessage = "El tipo de relleno es obligatorio.")]
        [EnumDataType(typeof(TipoRelleno), ErrorMessage = "Tipo de relleno inválido.")]
        public TipoRelleno Relleno { get; set; }

        [Required(ErrorMessage = "El tipo de envoltura es obligatorio.")]
        [EnumDataType(typeof(TipoEnvoltura), ErrorMessage = "Tipo de envoltura inválido.")]
        public TipoEnvoltura Envoltura { get; set; }

        [Required(ErrorMessage = "El nivel de picante es obligatorio.")]
        [EnumDataType(typeof(NivelPicante), ErrorMessage = "Nivel de picante inválido.")]
        public NivelPicante Picante { get; set; }

        [Required(ErrorMessage = "El precio por unidad es obligatorio.")]
        [Range(0.1, 1000, ErrorMessage = "El precio por unidad debe ser entre 0.1 y 1000.")]
        public decimal PrecioUnidad { get; set; }

        [Required(ErrorMessage = "El precio por media docena es obligatorio.")]
        [Range(0.1, 10000, ErrorMessage = "El precio por media docena debe ser entre 0.1 y 10000.")]
        public decimal PrecioMediaDocena { get; set; }

        [Required(ErrorMessage = "El precio por docena es obligatorio.")]
        [Range(0.1, 20000, ErrorMessage = "El precio por docena debe ser entre 0.1 y 20000.")]
        public decimal PrecioDocena { get; set; }
    }
}
