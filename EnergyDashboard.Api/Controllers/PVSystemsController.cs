using EnergyDashboard.Api.Data;
using EnergyDashboard.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnergyDashboard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PVSystemsController : ControllerBase
    {
        private readonly EnergyContext _context;

        public PVSystemsController(EnergyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PVSystem>>> GetPVSystems()
        {
            var pvsystems = await _context.PVSystems
                .Include(p => p.Measurements)
                .ToListAsync();

            return Ok(pvsystems);
        }
    }
}
