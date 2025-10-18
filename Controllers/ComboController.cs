using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CazuelaChapina.Api.Data;
using CazuelaChapina.Api.Models.Productos;
using CazuelaChapina.Api.Dtos.Productos;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;

namespace CazuelaChapina.Api.Controllers
{
    [Route("Api/[controller]")]
    [ApiController]
    [Authorize]
    public class CombosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CombosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ComboResponseDto>>> GetAll()
        {
            var combos = await _context.Combos
                .Include(c => c.ComboTamales)
                    .ThenInclude(ct => ct.Tamal)
                .Include(c => c.ComboBebidas)
                    .ThenInclude(cb => cb.Bebida)
                .Where(c => c.Activo)
                .ToListAsync();

            var response = combos.Select(combo => new ComboResponseDto
            {
                Id = combo.Id,
                Nombre = combo.Nombre,
                Descripcion = combo.Descripcion,
                Precio = combo.Precio,
                EsEstacional = combo.EsEstacional,
                DescripcionEstacional = combo.DescripcionEstacional,
                Activo = combo.Activo,
                Tamales = combo.ComboTamales.Select(ct => new ComboTamalResponseDto
                {
                    TamalId = ct.TamalId,
                    Nombre = ct.Tamal!.Nombre,
                    Cantidad = ct.Cantidad,
                    Presentacion = ct.Presentacion
                }).ToList(),
                Bebidas = combo.ComboBebidas.Select(cb => new ComboBebidaResponseDto
                {
                    BebidaId = cb.BebidaId,
                    Nombre = cb.Bebida!.Nombre,
                    Cantidad = cb.Cantidad,
                    Presentacion = cb.Presentacion
                }).ToList(),
                Extras = string.IsNullOrEmpty(combo.ExtrasJson)
                    ? new List<ExtraComboResponseDto>()
                    : JsonSerializer.Deserialize<List<ExtraComboResponseDto>>(combo.ExtrasJson)
            }).ToList();

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ComboResponseDto>> Create([FromBody] ComboCreateDto dto)
        {
            var combo = new Combo
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                EsEstacional = dto.EsEstacional,
                DescripcionEstacional = dto.DescripcionEstacional,
                Precio = dto.Precio,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow,
                Activo = true
            };

            combo.ComboTamales = dto.Tamales.Select(t => new ComboTamal
            {
                TamalId = t.TamalId,
                Cantidad = t.Cantidad,
                Presentacion = t.Presentacion
            }).ToList();

            combo.ComboBebidas = dto.Bebidas.Select(b => new ComboBebida
            {
                BebidaId = b.BebidaId,
                Cantidad = b.Cantidad,
                Presentacion = b.Presentacion
            }).ToList();

            if (dto.Extras != null && dto.Extras.Any())
            {
                combo.ExtrasJson = JsonSerializer.Serialize(dto.Extras);
            }

            _context.Combos.Add(combo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Combo registrado correctamente" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ComboCreateDto dto)
        {
            var combo = await _context.Combos
                .Include(c => c.ComboTamales)
                .Include(c => c.ComboBebidas)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (combo == null) return NotFound();

            combo.Nombre = dto.Nombre;
            combo.Descripcion = dto.Descripcion;
            combo.EsEstacional = dto.EsEstacional;
            combo.DescripcionEstacional = dto.DescripcionEstacional;
            combo.Precio = dto.Precio;
            combo.FechaActualizacion = DateTime.UtcNow;

            combo.ComboTamales.Clear();
            combo.ComboBebidas.Clear();

            combo.ComboTamales = dto.Tamales.Select(t => new ComboTamal
            {
                TamalId = t.TamalId,
                Cantidad = t.Cantidad,
                Presentacion = t.Presentacion
            }).ToList();

            combo.ComboBebidas = dto.Bebidas.Select(b => new ComboBebida
            {
                BebidaId = b.BebidaId,
                Cantidad = b.Cantidad,
                Presentacion = b.Presentacion
            }).ToList();

            combo.ExtrasJson = dto.Extras != null && dto.Extras.Any()
                ? JsonSerializer.Serialize(dto.Extras)
                : null;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Combo actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var combo = await _context.Combos.FindAsync(id);
            if (combo == null) return NotFound();

            combo.Activo = false;
            combo.FechaActualizacion = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Combo desactivado correctamente" });
        }
    }
}
