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
    public class BebidasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BebidasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BebidaResponseDto>>> GetAll()
        {
            var bebidas = await _context.Bebidas
                .Where(b => b.Activo)
                .ToListAsync();

            var response = bebidas.Select(b => new BebidaResponseDto
            {
                Id = b.Id,
                Nombre = b.Nombre,
                Descripcion = b.Descripcion,
                Tipo = b.Tipo,
                Endulzante = b.Endulzante,
                Toppings = b.Toppings,
                PrecioVaso = b.PrecioVaso,
                PrecioJarro = b.PrecioJarro,
                Activo = b.Activo,
                FechaCreacion = b.FechaCreacion,
                FechaActualizacion = b.FechaActualizacion
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BebidaResponseDto>> GetById(int id)
        {
            var b = await _context.Bebidas
                .Where(b => b.Activo && b.Id == id)
                .FirstOrDefaultAsync();

            if (b == null)
                return NotFound(new { message = "Bebida no encontrada." });

            var response = new BebidaResponseDto
            {
                Id = b.Id,
                Nombre = b.Nombre,
                Descripcion = b.Descripcion,
                Tipo = b.Tipo,
                Endulzante = b.Endulzante,
                Toppings = b.Toppings,
                PrecioVaso = b.PrecioVaso,
                PrecioJarro = b.PrecioJarro,
                Activo = b.Activo,
                FechaCreacion = b.FechaCreacion,
                FechaActualizacion = b.FechaActualizacion
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<BebidaResponseDto>> Create([FromBody] BebidaCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var bebida = new Bebida
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Tipo = dto.Tipo,
                Endulzante = dto.Endulzante,
                Toppings = dto.Toppings,
                PrecioVaso = dto.PrecioVaso,
                PrecioJarro = dto.PrecioJarro,
                Activo = true,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            };

            _context.Bebidas.Add(bebida);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Bebida registrada correctamente." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BebidaCreateDto dto)
        {
            var bebida = await _context.Bebidas.FindAsync(id);
            if (bebida == null || !bebida.Activo)
                return NotFound(new { message = "Bebida no encontrada." });

            bebida.Nombre = dto.Nombre;
            bebida.Descripcion = dto.Descripcion;
            bebida.Tipo = dto.Tipo;
            bebida.Endulzante = dto.Endulzante;
            bebida.Toppings = dto.Toppings;
            bebida.PrecioVaso = dto.PrecioVaso;
            bebida.PrecioJarro = dto.PrecioJarro;
            bebida.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Bebida actualizada correctamente." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var bebida = await _context.Bebidas.FindAsync(id);
            if (bebida == null)
                return NotFound(new { message = "Bebida no encontrada." });

            if (!bebida.Activo)
                return BadRequest(new { message = "La bebida ya está inactiva." });

            bebida.Activo = false;
            bebida.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Bebida desactivada correctamente." });
        }
    }
}
