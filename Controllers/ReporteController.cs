using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CazuelaChapina.Api.Data;
using System.Globalization;
using CazuelaChapina.Api.Models.Productos;
using CazuelaChapina.Api.Models.Inventarios;
using CazuelaChapina.Api.Services;
using Microsoft.AspNetCore.Authorization;

namespace CazuelaChapina.Api.Controllers
{
    [ApiController]
    [Route("Api/[controller]")]
    [Authorize]
    public class ReportesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly OpenRouterService _openRouter;

        public ReportesController(AppDbContext context, OpenRouterService openRouter)
        {
            _context = context;
            _openRouter = openRouter;
        }

        [HttpGet("ventas-resumen")]
        public async Task<ActionResult<object>> GetVentasResumen(
            DateTime fechaInicio,
            DateTime fechaFin,
            string modo = "diario",
            int? sucursalId = null
        )
        {
            fechaInicio = fechaInicio.Date;
            fechaFin = fechaFin.Date.AddDays(1).AddTicks(-1);

            var query = _context.Ventas
                .Where(v => v.Fecha >= fechaInicio && v.Fecha <= fechaFin);

            if (sucursalId.HasValue) {
                query = query.Where(v => v.SucursalId == sucursalId.Value);
            }

            if (modo.ToLower() == "mensual")
            {
                var resumen = await query
                    .GroupBy(v => new { v.Fecha.Year, v.Fecha.Month })
                    .Select(g => new
                    {
                        g.Key.Year,
                        g.Key.Month,
                        CantidadVentas = g.Count(),
                        Total = g.Sum(v => v.Total)
                    })
                    .ToListAsync();

                var resumenMensual = resumen
                    .Select(r => new
                    {
                        Fecha = $"{r.Year}-{r.Month:D2}",
                        r.CantidadVentas,
                        r.Total
                    })
                    .OrderBy(r => r.Fecha)
                    .ToList();

                return Ok(new
                {
                    modo = "mensual",
                    fechaInicio = fechaInicio.ToString("yyyy-MM-dd"),
                    fechaFin = fechaFin.ToString("yyyy-MM-dd"),
                    resumen = resumenMensual
                });
            } else {
                var resumenDiario = await query
                    .GroupBy(v => v.Fecha.Date)
                    .Select(g => new
                    {
                        Fecha = g.Key,
                        CantidadVentas = g.Count(),
                        Total = g.Sum(v => v.Total)
                    })
                    .OrderBy(g => g.Fecha)
                    .ToListAsync();

                return Ok(new
                {
                    modo = "diario",
                    fechaInicio = fechaInicio.ToString("yyyy-MM-dd"),
                    fechaFin = fechaFin.ToString("yyyy-MM-dd"),
                    resumen = resumenDiario
                });
            }
        }


        [HttpGet("tamales-mas-vendidos")]
        public async Task<ActionResult<object>> GetTamalesMasVendidos(
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null,
            int? sucursalId = null
        )
        {
            var inicio = fechaInicio ?? DateTime.UtcNow.Date;
            var fin = fechaFin?.AddDays(1).AddTicks(-1) ?? DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);

            var query = _context.VentaTamales
                .Include(vt => vt.Venta)
                .Include(vt => vt.Tamal)
                .Where(vt => vt.Venta != null && vt.Tamal != null)
                .Where(vt => vt.Venta.Fecha >= inicio && vt.Venta.Fecha <= fin)
                .AsQueryable();

            if (sucursalId.HasValue) {
                query = query.Where(vt => vt.Venta.SucursalId == sucursalId.Value);
            }

            var resumen = await query
                .GroupBy(vt => vt.TamalId)
                .Select(g => new
                {
                    TamalId = g.Key,
                    CantidadVendida = g.Sum(x => x.Cantidad)
                })
                .OrderByDescending(r => r.CantidadVendida)
                .ToListAsync();

            var tamales = await _context.Tamales
                .Where(t => resumen.Select(r => r.TamalId).Contains(t.Id))
                .Select(t => new { t.Id, t.Nombre })
                .ToListAsync();

            var final = resumen
                .Select(r => new
                {
                    r.TamalId,
                    Nombre = tamales.FirstOrDefault(t => t.Id == r.TamalId)?.Nombre,
                    r.CantidadVendida
                })
                .OrderByDescending(r => r.CantidadVendida)
                .ToList();

            return Ok(final);
        }

        [HttpGet("bebidas-preferidas-horario")]
        public async Task<ActionResult<object>> GetBebidasPreferidasPorHorario(
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null,
            int? sucursalId = null
        )
        {
            var inicio = fechaInicio ?? DateTime.UtcNow.Date;
            var fin = fechaFin?.AddDays(1).AddTicks(-1) ?? DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);

            var query = _context.VentaBebidas
                .Include(vb => vb.Bebida)
                .Include(vb => vb.Venta)
                .Where(vb => vb.Venta != null && vb.Bebida != null)
                .Where(vb => vb.Venta.Fecha >= inicio && vb.Venta.Fecha <= fin);

            if (sucursalId.HasValue) {
                query = query.Where(vb => vb.Venta.SucursalId == sucursalId.Value);
            }

            var ventas = await query.ToListAsync();

            var resumen = ventas
                .GroupBy(vb => new
                {
                    Hora = vb.Venta.Fecha.Hour,
                    vb.Bebida.Nombre
                })
                .Select(g => new
                {
                    Horario = $"{g.Key.Hora}:00",
                    Bebida = g.Key.Nombre,
                    CantidadVendida = g.Sum(x => x.Cantidad)
                })
                .OrderBy(g => g.Horario)
                .ToList();

            return Ok(resumen);
        }

        [HttpGet("proporcion-picante")]
        public async Task<ActionResult<object>> GetProporcionPicante(
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null,
            int? sucursalId = null
        )
        {
            var inicio = fechaInicio ?? DateTime.UtcNow.Date;
            var fin = fechaFin?.AddDays(1).AddTicks(-1) ?? DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);
    
            var query = _context.VentaTamales
                .Include(vt => vt.Tamal)
                .Include(vt => vt.Venta)
                .Where(vt => vt.Venta != null && vt.Tamal != null)
                .Where(vt => vt.Venta.Fecha >= inicio && vt.Venta.Fecha <= fin)
                .AsQueryable();

            if (sucursalId.HasValue) {
                query = query.Where(vt => vt.Venta.SucursalId == sucursalId.Value);
            }

            var ventaTamales = await query.ToListAsync();

            int total = ventaTamales.Sum(vt => vt.Cantidad);
            if (total == 0)
                return Ok(new { Picante = 0, NoPicante = 0, PicantePorcentaje = 0, NoPicantePorcentaje = 0 });

            int picante = ventaTamales
                .Where(vt => vt.Tamal.Picante == NivelPicante.Suave || vt.Tamal.Picante == NivelPicante.Chapin)
                .Sum(vt => vt.Cantidad);

            int noPicante = ventaTamales
                .Where(vt => vt.Tamal.Picante == NivelPicante.SinChile)
                .Sum(vt => vt.Cantidad);

            return Ok(new
            {
                Picante = picante,
                NoPicante = noPicante,
                PicantePorcentaje = Math.Round((double)picante / total * 100, 2),
                NoPicantePorcentaje = Math.Round((double)noPicante / total * 100, 2)
            });
        }


        [HttpGet("resumen-reportes-llm")]
        public async Task<ActionResult<object>> GetResumenVentasLLM(
            [FromQuery] string tipo = "tamales",
            [FromQuery] DateTime? fechaInicio = null,
            [FromQuery] DateTime? fechaFin = null,
            [FromQuery] string textoExtra = null,
            [FromQuery] string? modo = "diario",
            [FromQuery] int? sucursalId = null
        )
        {
            string prompt = "";

            if (tipo.ToLower() == "tamales") {
                var tamalesResult = await GetTamalesMasVendidos(fechaInicio, fechaFin, sucursalId);
                object tamalesData = null;

                if (tamalesResult.Result is OkObjectResult okTamales)
                    tamalesData = okTamales.Value;

                if (tamalesData == null)
                    return Ok(new { resumen = "No hay datos de tamales vendidos." });

                prompt = $"Genera un resumen breve en **español guatemalteco**, usando expresiones locales, sobre los tamales más vendidos: {System.Text.Json.JsonSerializer.Serialize(tamalesData)}";
            } else if (tipo.ToLower() == "ventas") {
                var ventasResult = await GetVentasResumen(
                    fechaInicio ?? DateTime.UtcNow.AddMonths(-1),
                    fechaFin ?? DateTime.UtcNow,
                    modo,
                    sucursalId
                );

                object ventasData = null;

                if (ventasResult.Result is OkObjectResult okVentas)
                    ventasData = okVentas.Value;

                if (ventasData == null)
                    return Ok(new { resumen = "No hay datos de ventas en el rango solicitado." });

                prompt = $"Genera un resumen breve de las ventas diarias en el último mes, **en español guatemalteco**, usando expresiones locales: {System.Text.Json.JsonSerializer.Serialize(ventasData)}";
            } else if (tipo.ToLower() == "bebidas") {
                var bebidasResult = await GetBebidasPreferidasPorHorario(
                    fechaInicio ?? DateTime.UtcNow.AddDays(-7),
                    fechaFin ?? DateTime.UtcNow,
                    sucursalId
                );

                object bebidasData = null;
                if (bebidasResult.Result is OkObjectResult okBebidas)
                    bebidasData = okBebidas.Value;

                if (bebidasData == null)
                    return Ok(new { resumen = "No hay datos de bebidas en el rango solicitado." });

                prompt = $"Genera un resumen de las bebidas más vendidas por horario, **en español guatemalteco**, usando expresiones locales: {System.Text.Json.JsonSerializer.Serialize(bebidasData)}";
            } else if (tipo.ToLower() == "combos") {
                var tamalesResult = await GetTamalesMasVendidos(fechaInicio, fechaFin, sucursalId);
                object tamalesData = null;
                if (tamalesResult.Result is OkObjectResult okTamales)
                    tamalesData = okTamales.Value;

                var bebidasResult = await GetBebidasPreferidasPorHorario(
                    fechaInicio ?? DateTime.UtcNow.AddDays(-7),
                    fechaFin ?? DateTime.UtcNow,
                    sucursalId
                );
                object bebidasData = null;
                if (bebidasResult.Result is OkObjectResult okBebidas)
                    bebidasData = okBebidas.Value;

                if (tamalesData == null && bebidasData == null)
                    return Ok(new { resumen = "No hay datos de tamales ni bebidas para generar combos." });

                prompt = $"Basado en los tamales más vendidos: {System.Text.Json.JsonSerializer.Serialize(tamalesData)} " +
                        $"y las bebidas más populares: {System.Text.Json.JsonSerializer.Serialize(bebidasData)}, " +
                        $"genera ideas de combos atractivos que podrían venderse juntos, por lo menos 4, **usando lenguaje en español guatemalteco con expresiones locales**.";
            } else {
                return BadRequest("Tipo no válido. Opciones: tamales, ventas, bebidas.");
            }

            if (!string.IsNullOrEmpty(textoExtra)) {
                prompt += $" Además, toma en cuenta este comentario adicional: {textoExtra}";
            }

            var respuesta = await _openRouter.GenerarRespuesta(prompt);
            return Ok(new { resumen = respuesta });
        }

        [HttpGet("utilidades-por-linea")]
        public async Task<ActionResult<object>> GetUtilidadesPorLinea(
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null,
            int? sucursalId = null
        )
        {
            var inicio = fechaInicio ?? DateTime.MinValue;
            var fin = fechaFin?.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var tamalesQuery = _context.VentaTamales
                .Where(vt => vt.Venta.Fecha >= inicio && vt.Venta.Fecha <= fin);

            var bebidasQuery = _context.VentaBebidas
                .Where(vb => vb.Venta.Fecha >= inicio && vb.Venta.Fecha <= fin);

            var combosQuery = _context.VentaCombos
                .Where(vc => vc.Venta.Fecha >= inicio && vc.Venta.Fecha <= fin);

            if (sucursalId.HasValue) {
                tamalesQuery = tamalesQuery.Where(vt => vt.Venta.SucursalId == sucursalId.Value);
                bebidasQuery = bebidasQuery.Where(vb => vb.Venta.SucursalId == sucursalId.Value);
                combosQuery = combosQuery.Where(vc => vc.Venta.SucursalId == sucursalId.Value);
            }

            var tamales = await tamalesQuery.ToListAsync();
            var bebidas = await bebidasQuery.ToListAsync();
            var combos = await combosQuery.ToListAsync();

            decimal totalTamales = tamales.Sum(vt => vt.Precio * vt.Cantidad);
            decimal totalBebidas = bebidas.Sum(vb => vb.Precio * vb.Cantidad);
            decimal totalCombos = combos.Sum(vc => vc.Precio * vc.Cantidad);

            return Ok(new
            {
                Tamales = totalTamales,
                Bebidas = totalBebidas,
                Combos = totalCombos,
                Total = totalTamales + totalBebidas + totalCombos
            });
        }


        [HttpGet("desperdicio")]
        public async Task<ActionResult<object>> GetDesperdicio(
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null,
            int? sucursalId = null
        )
        {
            var inicio = fechaInicio ?? DateTime.MinValue;
            var fin = fechaFin?.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var query = _context.InventarioMovimientos
                .Include(im => im.Inventario)
                .ThenInclude(i => i.Sucursal)
                .Where(im => im.Tipo == TipoMovimiento.Merma
                            && im.Fecha >= inicio
                            && im.Fecha <= fin);

            if (sucursalId.HasValue) {
                query = query.Where(im => im.Inventario.SucursalId == sucursalId.Value);
            }

            var desperdicio = await query
                .GroupBy(im => im.InventarioId)
                .Select(g => new
                {
                    Nombre = g.First().Inventario.Nombre + " - sucursal: " + g.First().Inventario.Sucursal.Nombre,
                    CantidadMerma = g.Sum(x => x.Cantidad)
                })
                .ToListAsync();

            return Ok(desperdicio);
        }
    }
}
