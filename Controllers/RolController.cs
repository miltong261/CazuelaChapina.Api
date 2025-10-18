using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CazuelaChapina.Api.Data;
using CazuelaChapina.Api.Dtos.Usuarios;
using CazuelaChapina.Api.Models.Usuarios;
using Microsoft.AspNetCore.Authorization;

namespace CazuelaChapina.Api.Controllers
{
    [Route("Api/[controller]")]
    [ApiController]
    [Authorize]
    public class RolesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RolesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RolResponseDto>>> GetAll()
        {
            var roles = await _context.Roles.ToListAsync();

            var dtos = roles.Select(r => new RolResponseDto
            {
                Id = r.Id,
                Nombre = r.Nombre
            });

            return Ok(dtos);
        }
    }
}
