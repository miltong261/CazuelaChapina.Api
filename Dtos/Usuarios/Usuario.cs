using System.ComponentModel.DataAnnotations;

namespace CazuelaChapina.Api.Dtos.Usuarios
{
    public class UsuarioCreateDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "El email no es válido.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "El rol es obligatorio.")]
        public int RolId { get; set; }

        [Required(ErrorMessage = "La sucursal es obligatoria.")]
        public int SucursalId { get; set; }
    }

    public class UsuarioResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public int SucursalId { get; set; }
        public string Sucursal { get; set; } = null!;
        public bool Activo { get; set; }
    }
}
