using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CazuelaChapina.Api.Data;
using CazuelaChapina.Api.Models.Usuarios;
using CazuelaChapina.Api.Dtos.Usuarios;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using CazuelaChapina.Api.Models;
using CazuelaChapina.Api.Services;

namespace CazuelaChapina.Api.Controllers
{
    [Route("Api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IEmailQueue _emailQueue;

        public UsuariosController(AppDbContext context, IEmailService emailService, IEmailQueue emailQueue)
        {
            _context = context;
            _emailService = emailService;
            _emailQueue = emailQueue;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> GetAll()
        {
            var users = await _context.Usuarios
                .Include(u => u.Rol)
                .Include(s => s.Sucursal)
                .Where(u => u.Activo)
                .ToListAsync();

            var dtos = users.Select(u => new UsuarioResponseDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Email = u.Email,
                Rol = u.Rol.Nombre,
                SucursalId = u.SucursalId,
                Sucursal = u.Sucursal.Nombre,
                Activo = u.Activo
            });

            return Ok(dtos);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<UsuarioResponseDto>> Create([FromBody] UsuarioCreateDto dto)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { message = "El email ya está registrado." });

            var password = GenerarPasswordAleatoria(10);

            var user = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                RolId = dto.RolId,
                SucursalId = dto.SucursalId,
                Activo = true,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            };

            _context.Usuarios.Add(user);
            await _context.SaveChangesAsync();

            if (_emailService.IsConfigured) {
                var message = new EmailMessage(
                    user.Email,
                    "Cuenta creada en Cazuela Chapina",
                    $@"
                    <h2>Hola {user.Nombre},</h2>
                    <p>Tu cuenta ha sido creada correctamente.</p>
                    <p>Estas son tus credenciales:</p>
                    <br>
                    <p><strong>Correo:</strong> {user.Email}<br/>
                    <strong>Contraseña:</strong> {password}</p>"
                );

                await _emailQueue.EnqueueAsync(message);
            }

            var response = new UsuarioResponseDto
            {
                Id = user.Id,
                Nombre = user.Nombre,
                Email = user.Email,
                Rol = (await _context.Roles.FindAsync(user.RolId))!.Nombre,
                SucursalId = user.SucursalId,
                Activo = user.Activo
            };

            return Ok(new { message = "Usuario registrado correctamente." });
        }

        private static string GenerarPasswordAleatoria(int length)
        {
            const string caracteres = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@$?";
            var random = new Random();
            return new string(Enumerable.Repeat(caracteres, length)
                .Select(c => c[random.Next(c.Length)]).ToArray());
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound(new { message = "Usuario no encontrado." });

            if (!usuario.Activo)
                return BadRequest(new { message = "El usuario ya está inactivo." });

            usuario.Activo = false;
            usuario.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario desactivado correctamente." });
        }
    }
}
