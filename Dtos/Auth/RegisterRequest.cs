using System.ComponentModel.DataAnnotations;

namespace CazuelaChapina.Api.Dtos.Auth
{
    public class RegisterRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Nombre { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = null!;

        [Required]
        public int RolId { get; set; }

        [Required]
        public int SucursalId { get; set; }
    }
}
