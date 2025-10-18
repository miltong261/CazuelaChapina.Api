using System.ComponentModel.DataAnnotations;

namespace CazuelaChapina.Api.Models.Usuarios
{
    public class Rol
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        public List<Usuario> Usuarios { get; set; } = new();
    }
}
