using System.ComponentModel.DataAnnotations;
using CazuelaChapina.Api.Models.Productos;

namespace CazuelaChapina.Api.Dtos.Productos
{
    public class ComboResponseDto : ProductoResponseDto
    {
        public bool EsEstacional { get; set; }
        public string? DescripcionEstacional { get; set; }
        public decimal Precio { get; set; }

        public List<ComboTamalResponseDto> Tamales { get; set; } = new();
        public List<ComboBebidaResponseDto> Bebidas { get; set; } = new();

        public List<ExtraComboResponseDto> Extras { get; set; } = new();
    }

    public class ExtraComboResponseDto
    {
        public string Nombre { get; set; } = "";
        public int Cantidad { get; set; } = 1;
    }


    public class ComboTamalResponseDto
    {
        public int TamalId { get; set; }
        public string Nombre { get; set; } = null!;
        public int Cantidad { get; set; }
        public PresentacionTamal Presentacion { get; set; }
    }

    public class ComboBebidaResponseDto
    {
        public int BebidaId { get; set; }
        public string Nombre { get; set; } = null!;
        public int Cantidad { get; set; }
        public PresentacionBebida Presentacion { get; set; }
    }

    public class ComboCreateDto : ProductoCreateDto
    {
        [Required(ErrorMessage = "El precio del combo es obligatorio.")]
        [Range(0.1, 50000, ErrorMessage = "El precio del combo debe ser entre 0.1 y 50000.")]
        public decimal Precio { get; set; }

        public bool EsEstacional { get; set; } = false;

        [StringLength(200, ErrorMessage = "La descripción estacional no puede superar los 200 caracteres.")]
        public string? DescripcionEstacional { get; set; }

        public List<ComboTamalDto> Tamales { get; set; } = new();
        public List<ComboBebidaDto> Bebidas { get; set; } = new();

        public List<ExtraComboCreateDto>? Extras { get; set; }
    }

    public class ExtraComboCreateDto
    {
        [Required]
        public string Nombre { get; set; } = "";

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; } = 1;
    }

    public class ComboTamalDto
    {
        [Required]
        public int TamalId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; } = 1;

        [Required]
        public PresentacionTamal Presentacion { get; set; } = PresentacionTamal.Unidad;
    }

    public class ComboBebidaDto
    {
        [Required]
        public int BebidaId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; } = 1;

        [Required]
        public PresentacionBebida Presentacion { get; set; } = PresentacionBebida.Vaso12Oz;
    }
}
