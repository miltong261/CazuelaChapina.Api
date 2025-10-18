using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CazuelaChapina.Api.Data;
using CazuelaChapina.Api.Models.Inventarios;
using CazuelaChapina.Api.Dtos.Inventario;
using Microsoft.AspNetCore.Authorization;

namespace CazuelaChapina.Api.Controllers
{
    [ApiController]
    [Route("Api/[controller]")]
    [Authorize]
    public class InventarioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InventarioController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventarioResponseDto>>> GetInventarioPorSucursal()
        {
            var query = _context.Inventarios
                .Include(i => i.Sucursal)
                .AsQueryable();

            var inventario = await query
                .Select(i => new InventarioResponseDto
                {
                    Id = i.Id,
                    Nombre = i.Nombre,
                    Categoria = i.Categoria,
                    Unidad = i.Unidad,
                    StockActual = i.StockActual,
                    CostoPromedio = i.CostoPromedio,
                    Sucursal = i.Sucursal.Nombre
                })
                .ToListAsync();

            return Ok(inventario);
        }

        [HttpPost]
        public async Task<ActionResult> CrearInventario([FromBody] InventarioCreateDto dto)
        {
            var inventario = new Inventario
            {
                Nombre = dto.Nombre,
                Categoria = dto.Categoria,
                Unidad = dto.Unidad,
                StockActual = dto.StockActual,
                CostoPromedio = dto.CostoPromedio,
                SucursalId = dto.SucursalId
            };

            _context.Inventarios.Add(inventario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Inventario creado correctamente" });
        }

        [HttpPost("movimiento")]
        public async Task<ActionResult> RegistrarMovimiento([FromBody] InventarioMovimientoDto dto)
        {
            var inventario = await _context.Inventarios
                .FirstOrDefaultAsync(i => i.Id == dto.InventarioId);

            if (inventario == null)
                return NotFound("Inventario no encontrado");

            switch (dto.Tipo)
            {
                case TipoMovimiento.Entrada:
                    inventario.StockActual += dto.Cantidad;
                    break;
                case TipoMovimiento.Salida:
                case TipoMovimiento.Merma:
                    if (inventario.StockActual < dto.Cantidad)
                        return BadRequest("Stock insuficiente");
                    inventario.StockActual -= dto.Cantidad;
                    break;
            }

            var movimiento = new InventarioMovimiento
            {
                InventarioId = dto.InventarioId,
                Tipo = dto.Tipo,
                Cantidad = dto.Cantidad,
                Observacion = dto.Observacion,
                UsuarioId = dto.UsuarioId
            };

            inventario.FechaActualizacion = DateTime.UtcNow;

            _context.InventarioMovimientos.Add(movimiento);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Movimiento registrado correctamente" });
        }

        [HttpGet("movimientos/{inventarioId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetMovimientos(int inventarioId)
        {
            var movimientos = await _context.InventarioMovimientos
                .Include(m => m.Usuario)
                .Where(m => m.InventarioId == inventarioId)
                .OrderByDescending(m => m.Fecha)
                .Select(m => new
                {
                    m.Id,
                    m.Tipo,
                    m.Cantidad,
                    m.Observacion,
                    m.Fecha,
                    usuario = m.Usuario.Nombre
                })
                .ToListAsync();

            return Ok(movimientos);
        }
    }
}
