using EnergyDashboard.Api.Data;
using EnergyDashboard.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnergyDashboard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly EnergyContext _context;

        public RolesController(EnergyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles()
        {
            var roles = await _context.Roles
                .Include(r => r.Users)
                .ToListAsync();

            return Ok(roles);
        }
    }
}

