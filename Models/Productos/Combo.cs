using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace CazuelaChapina.Api.Models.Productos
{
    public class Combo : Producto
    {
        [Required]
        public bool EsEstacional { get; set; } = false;

        public string? DescripcionEstacional { get; set; }

        public List<ComboTamal> ComboTamales { get; set; } = new();
        public List<ComboBebida> ComboBebidas { get; set; } = new();

        public string? ExtrasJson { get; set; }

        public List<ExtraCombo> GetExtras()
        {
            if (string.IsNullOrEmpty(ExtrasJson)) return new();
            return JsonSerializer.Deserialize<List<ExtraCombo>>(ExtrasJson) ?? new();
        }

        public void SetExtras(List<ExtraCombo> extras)
        {
            ExtrasJson = JsonSerializer.Serialize(extras);
        }

        [Required]
        public decimal Precio { get; set; }
    }

    public class ComboTamal
    {
        [Required]
        public int ComboId { get; set; }
        public Combo Combo { get; set; } = null!;

        [Required]
        public int TamalId { get; set; }
        public Tamal Tamal { get; set; } = null!;

        [Required]
        public int Cantidad { get; set; } = 1;

        [Required]
        public PresentacionTamal Presentacion { get; set; } = PresentacionTamal.Unidad;
    }

    public class ComboBebida
    {
        [Required]
        public int ComboId { get; set; }
        public Combo Combo { get; set; } = null!;

        [Required]
        public int BebidaId { get; set; }
        public Bebida Bebida { get; set; } = null!;

        [Required]
        public int Cantidad { get; set; } = 1;

        [Required]
        public PresentacionBebida Presentacion { get; set; } = PresentacionBebida.Vaso12Oz;
    }

    public class ExtraCombo
    {
        public string Nombre { get; set; } = "";
        public int Cantidad { get; set; } = 1;
    }
}
