using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CazuelaChapina.Api.Data;
using CazuelaChapina.Api.Models.Ventas;
using CazuelaChapina.Api.Dtos.Ventas;
using CazuelaChapina.Api.Dtos.Productos ;
using CazuelaChapina.Api.Models.Productos;
using Microsoft.AspNetCore.Authorization;
using CazuelaChapina.Api.Models.Usuarios;
using CazuelaChapina.Api.Models.Sucursales;

namespace CazuelaChapina.Api.Controllers
{
    [ApiController]
    [Route("Api/[controller]")]
    [Authorize]
    public class VentasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VentasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VentaResponseDto>>> GetAll(
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null,
            int? sucursalId = null
        )
        {
            var userIdClaim = User.FindFirst("id")?.Value;
            var rolClaim = User.FindFirst("rol")?.Value;
            var sucursalClaim = User.FindFirst("sucursalId")?.Value;

            int userId = int.TryParse(userIdClaim, out var uid) ? uid : 0;
            int userSucursalId = int.TryParse(sucursalClaim, out var sid) ? sid : 0;

            var query = _context.Ventas
                .Include(v => v.Usuario)  
                .Include(v => v.Sucursal) 
                .Include(v => v.VentaTamales)
                .Include(v => v.VentaBebidas)
                .Include(v => v.VentaCombos)
                .AsQueryable();

            if (fechaInicio.HasValue)
                query = query.Where(v => v.Fecha >= fechaInicio.Value.Date);

            if (fechaFin.HasValue)
                query = query.Where(v => v.Fecha <= fechaFin.Value.Date.AddDays(1).AddTicks(-1));

            if (rolClaim == "Vendedor") {
                query = query.Where(v => v.SucursalId == userSucursalId);
                query = query.Where(v => v.UsuarioId == userId);
            } else {
                if (sucursalId.HasValue) {
                    query = query.Where(v => v.SucursalId == sucursalId);
                }
            }

            var ventas = await query
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();

            var response = ventas.Select(v => new VentaResponseDto
            {
                Id = v.Id,
                Fecha = v.Fecha,
                Tipo = v.Tipo,
                Pago = v.Pago,
                ClienteNombre = v.ClienteNombre,
                Total = v.Total,
                Mesa = v.Mesa,
                Usuario = v.Usuario?.Nombre,      
                Sucursal = v.Sucursal?.Nombre,     
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult> GetById(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Usuario)
                .Include(v => v.Sucursal)
                .Include(v => v.VentaTamales)
                    .ThenInclude(vt => vt.Tamal)
                .Include(v => v.VentaBebidas)
                    .ThenInclude(vb => vb.Bebida)
                .Include(v => v.VentaCombos)
                    .ThenInclude(vc => vc.Combo)
                        .ThenInclude(c => c.ComboTamales)
                            .ThenInclude(ct => ct.Tamal)
                .Include(v => v.VentaCombos)
                    .ThenInclude(vc => vc.Combo)
                        .ThenInclude(c => c.ComboBebidas)
                            .ThenInclude(cb => cb.Bebida)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
                return NotFound(new { message = "Venta no encontrada" });

            var result = new
            {
                id = venta.Id,
                fecha = venta.Fecha,
                tipo = venta.Tipo,
                pago = venta.Pago,
                clienteNombre = venta.ClienteNombre,
                clienteTelefono = venta.ClienteTelefono,
                clienteDireccion = venta.ClienteDireccion,
                total = venta.Total,
                mesa = venta.Mesa,
                usuario = venta.Usuario?.Nombre,
                sucursal = venta.Sucursal?.Nombre,
                tamales = venta.VentaTamales.Select(t => new
                {
                    nombre = t.Tamal!.Nombre,
                    presentacion = t.Presentacion,
                    cantidad = t.Cantidad,
                    precio = t.Precio
                }).ToList(),
                bebidas = venta.VentaBebidas.Select(b => new
                {
                    nombre = b.Bebida!.Nombre,
                    presentacion = b.Presentacion,
                    cantidad = b.Cantidad,
                    precio = b.Precio
                }).ToList(),
                combos = venta.VentaCombos.Select(c => new
                {
                    nombre = c.Combo!.Nombre,
                    cantidad = c.Cantidad,
                    precio = c.Precio,
                    detalles = new
                    {
                        tamales = c.Combo.ComboTamales.Select(ct => new
                        {
                            nombre = ct.Tamal!.Nombre,
                            presentacion = ct.Presentacion,
                            cantidad = ct.Cantidad
                        }).ToList(),
                        bebidas = c.Combo.ComboBebidas.Select(cb => new
                        {
                            nombre = cb.Bebida!.Nombre,
                            presentacion = cb.Presentacion,
                            cantidad = cb.Cantidad
                        }).ToList()
                    }
                }).ToList()
            };

            return Ok(result);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<VentaResponseDto>> Create([FromBody] VentaCreateDto dto)
        {
            var venta = new Venta
            {
                ClienteNombre = dto.ClienteNombre,
                ClienteTelefono = dto.ClienteTelefono,
                ClienteDireccion = dto.ClienteDireccion,
                UsuarioId = dto.UsuarioId,
                SucursalId = dto.SucursalId,
                Tipo = dto.Tipo,
                Pago = dto.Pago,
                Mesa = dto.Mesa,
                Fecha = DateTime.UtcNow,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            };

            decimal total = 0;

            foreach (var t in dto.Tamales)
            {
                venta.VentaTamales.Add(new VentaTamal
                {
                    TamalId = t.TamalId,
                    Cantidad = t.Cantidad,
                    Presentacion = t.Presentacion,
                    Precio = t.Precio
                });

                total += t.Precio * t.Cantidad;
            }

            foreach (var b in dto.Bebidas)
            {
                venta.VentaBebidas.Add(new VentaBebida
                {
                    BebidaId = b.BebidaId,
                    Cantidad = b.Cantidad,
                    Presentacion = b.Presentacion,
                    Precio = b.Precio
                });

                total += b.Precio * b.Cantidad;
            }

            foreach (var c in dto.Combos)
            {
                venta.VentaCombos.Add(new VentaCombo
                {
                    ComboId = c.ComboId,
                    Cantidad = c.Cantidad,
                    Precio = c.Precio
                });

                total += c.Precio * c.Cantidad;
            }

            venta.Total = total;

            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Venta creada exitosamente" });
        }
    }
}
