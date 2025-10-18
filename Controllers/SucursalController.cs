using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CazuelaChapina.Api.Data;
using CazuelaChapina.Api.Models.Sucursales;
using CazuelaChapina.Api.Dtos.Sucursales;
using Microsoft.AspNetCore.Authorization;

namespace CazuelaChapina.Api.Controllers
{
    [Route("Api/[controller]")]
    [ApiController]
    [Authorize]
    public class SucursalesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SucursalesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SucursalResponseDto>>> GetAll()
        {
            var sucursales = await _context.Sucursales
                .Where(s => s.Activo)
                .ToListAsync();

            var response = sucursales.Select(s => new SucursalResponseDto
            {
                Id = s.Id,
                Nombre = s.Nombre,
                Direccion = s.Direccion,
                Telefono = s.Telefono,
                Activo = s.Activo,
                FechaCreacion = s.FechaCreacion,
                FechaActualizacion = s.FechaActualizacion
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<SucursalResponseDto>> GetById(int id)
        {
            var s = await _context.Sucursales.FindAsync(id);
            if (s == null || !s.Activo)
                return NotFound(new { message = "Sucursal no encontrada." });

            var response = new SucursalResponseDto
            {
                Id = s.Id,
                Nombre = s.Nombre,
                Direccion = s.Direccion,
                Telefono = s.Telefono,
                Activo = s.Activo,
                FechaCreacion = s.FechaCreacion,
                FechaActualizacion = s.FechaActualizacion
            };

            return Ok(response);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<SucursalResponseDto>> Create([FromBody] SucursalCreateDto dto)
        {
            var sucursal = new Sucursal
            {
                Nombre = dto.Nombre,
                Direccion = dto.Direccion,
                Telefono = dto.Telefono,
                Activo = dto.Activo,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            };

            _context.Sucursales.Add(sucursal);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Sucursal registrada correctamente" });
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] SucursalCreateDto dto)
        {
            var sucursal = await _context.Sucursales.FindAsync(id);
            if (sucursal == null) return NotFound();

            sucursal.Nombre = dto.Nombre;
            sucursal.Direccion = dto.Direccion;
            sucursal.Telefono = dto.Telefono;
            sucursal.Activo = dto.Activo;
            sucursal.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Sucursal actualizada correctamente" });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var sucursal = await _context.Sucursales.FindAsync(id);
            if (sucursal == null)
                return NotFound(new { message = "Sucursal no encontrada." });

            if (!sucursal.Activo)
                return BadRequest(new { message = "La sucursal ya está inactiva." });

            sucursal.Activo = false;
            sucursal.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Sucursal desactivada correctamente." });
        }
    }
}
