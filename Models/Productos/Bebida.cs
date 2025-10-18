using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace CazuelaChapina.Api.Models.Productos
{
    public class Bebida : Producto
    {
        [Required]
        public TipoBebida Tipo { get; set; }

        [Required]
        public Endulzante Endulzante { get; set; }

        [NotMapped]
        public List<Topping> Toppings { get; set; } = new();

        [Required]
        public string ToppingsJson
        {
            get => JsonSerializer.Serialize(Toppings);
            set => Toppings = string.IsNullOrEmpty(value)
                ? new List<Topping>()
                : JsonSerializer.Deserialize<List<Topping>>(value) ?? new List<Topping>();
        }

        [Required]
        public decimal PrecioVaso { get; set; }

        [Required]
        public decimal PrecioJarro { get; set; }
    }
}
