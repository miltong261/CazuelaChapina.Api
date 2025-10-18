using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Productos;

namespace CazuelaChapina.Api.Dtos.Productos
{
    public class BebidaResponseDto : ProductoResponseDto
    {
        public TipoBebida Tipo { get; set; }
        public Endulzante Endulzante { get; set; }
        public List<Topping> Toppings { get; set; } = new();
        public decimal PrecioVaso { get; set; }
        public decimal PrecioJarro { get; set; }
    }

    public class BebidaCreateDto : ProductoCreateDto
    {
        [Required(ErrorMessage = "El tipo de bebida es obligatorio.")]
        [EnumDataType(typeof(TipoBebida), ErrorMessage = "Tipo de bebida inválido.")]
        public TipoBebida Tipo { get; set; }

        [Required(ErrorMessage = "El endulzante es obligatorio.")]
        [EnumDataType(typeof(Endulzante), ErrorMessage = "Endulzante inválido.")]
        public Endulzante Endulzante { get; set; }

        public List<Topping> Toppings { get; set; } = new();

        [Required(ErrorMessage = "El precio de vaso es obligatorio.")]
        [Range(0.1, 1000, ErrorMessage = "El precio del vaso debe ser entre 0.1 y 1000.")]
        public decimal PrecioVaso { get; set; }

        [Required(ErrorMessage = "El precio de jarro es obligatorio.")]
        [Range(0.1, 1000, ErrorMessage = "El precio del jarro debe ser entre 0.1 y 1000.")]
        public decimal PrecioJarro { get; set; }
    }
}
