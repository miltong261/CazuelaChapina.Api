using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CazuelaChapina.Api.Data;
using CazuelaChapina.Api.Dtos.Auth;
using CazuelaChapina.Api.Models.Usuarios;
using CazuelaChapina.Api.Services;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;

namespace CazuelaChapina.Api.Controllers
{
    [ApiController]
    [Route("Api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwt;

        public AuthController(AppDbContext context, JwtService jwt)
        {
            _context = context;
            _jwt = jwt;
        }

        [HttpPost("Login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Sucursal)
                .FirstOrDefault(u => u.Email == request.Email);

            if (user == null || user.Activo == false || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized("Credenciales inválidas.");

            if (user.Rol == null)
                return BadRequest("El usuario no tiene un rol asignado.");

            var token = _jwt.GenerarToken(user);

            return Ok(new { token });
        }

        [HttpGet("Me")]
        [Authorize]
        public IActionResult Me()
        {
            var email = User.Identity?.Name; 
            if (string.IsNullOrEmpty(email))
                return Unauthorized();

            var sucursalIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sucursalId")?.Value;
            int.TryParse(sucursalIdClaim, out int sucursalId);

            var user = _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Sucursal)
                .FirstOrDefault(u => u.Email == email);

            if (user == null)
                return NotFound();

            return Ok(new
            {
                user.Id,
                user.Nombre,
                user.Email,
                rol = user.Rol.Nombre,
                sucursalId = user.SucursalId,
                sucursalNombre = user.Sucursal.Nombre
            });
        }
    }
}
