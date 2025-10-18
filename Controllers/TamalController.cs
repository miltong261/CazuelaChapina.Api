using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CazuelaChapina.Api.Data;
using CazuelaChapina.Api.Models.Productos;
using CazuelaChapina.Api.Dtos.Productos;
using Microsoft.AspNetCore.Authorization;

namespace CazuelaChapina.Api.Controllers
{
    [Route("Api/[controller]")]
    [ApiController]
    [Authorize]
    public class TamalesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TamalesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TamalResponseDto>>> GetAll()
        {
            var tamales = await _context.Tamales
                .Where(t => t.Activo)
                .ToListAsync();

            var response = tamales.Select(t => new TamalResponseDto
            {
                Id = t.Id,
                Nombre = t.Nombre,
                Descripcion = t.Descripcion,
                Masa = t.Masa,
                Relleno = t.Relleno,
                Envoltura = t.Envoltura,
                Picante = t.Picante,
                PrecioUnidad = t.PrecioUnidad,
                PrecioMediaDocena = t.PrecioMediaDocena,
                PrecioDocena = t.PrecioDocena,
                Activo = t.Activo,
                FechaCreacion = t.FechaCreacion,
                FechaActualizacion = t.FechaActualizacion
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<TamalResponseDto>> GetById(int id)
        {
            var t = await _context.Tamales
                .Where(t => t.Activo && t.Id == id)
                .FirstOrDefaultAsync();

            if (t == null)
                return NotFound(new { message = "Tamal no encontrado." });

            var response = new TamalResponseDto
            {
                Id = t.Id,
                Nombre = t.Nombre,
                Descripcion = t.Descripcion,
                Masa = t.Masa,
                Relleno = t.Relleno,
                Envoltura = t.Envoltura,
                Picante = t.Picante,
                PrecioUnidad = t.PrecioUnidad,
                PrecioMediaDocena = t.PrecioMediaDocena,
                PrecioDocena = t.PrecioDocena,
                Activo = t.Activo,
                FechaCreacion = t.FechaCreacion,
                FechaActualizacion = t.FechaActualizacion
            };

            return Ok(response);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<TamalResponseDto>> Create([FromBody] TamalCreateDto dto)
        {
            var tamal = new Tamal
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Masa = dto.Masa,
                Relleno = dto.Relleno,
                Envoltura = dto.Envoltura,
                Picante = dto.Picante,
                PrecioUnidad = dto.PrecioUnidad,
                PrecioMediaDocena = dto.PrecioMediaDocena,
                PrecioDocena = dto.PrecioDocena,
                Activo = true,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            };

            _context.Tamales.Add(tamal);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tamal registrado correctamente." });
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] TamalCreateDto dto)
        {
            var tamal = await _context.Tamales.FindAsync(id);
            if (tamal == null || !tamal.Activo)
                return NotFound(new { message = "Tamal no encontrado." });

            tamal.Nombre = dto.Nombre;
            tamal.Descripcion = dto.Descripcion;
            tamal.Masa = dto.Masa;
            tamal.Relleno = dto.Relleno;
            tamal.Envoltura = dto.Envoltura;
            tamal.Picante = dto.Picante;
            tamal.PrecioUnidad = dto.PrecioUnidad;
            tamal.PrecioMediaDocena = dto.PrecioMediaDocena;
            tamal.PrecioDocena = dto.PrecioDocena;
            tamal.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Tamal actualizado correctamente." });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var tamal = await _context.Tamales.FindAsync(id);
            if (tamal == null)
                return NotFound(new { message = "Tamal no encontrado." });

            if (!tamal.Activo)
                return BadRequest(new { message = "El tamal ya está inactivo." });

            tamal.Activo = false;
            tamal.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Tamal desactivado correctamente." });
        }
    }
}
