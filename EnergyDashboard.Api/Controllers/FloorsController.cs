using EnergyDashboard.Api.Data;
using EnergyDashboard.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnergyDashboard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FloorsController : ControllerBase
    {
        private readonly EnergyContext _context;

        public FloorsController(EnergyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Floor>>> GetFloors()
        {
            var floors = await _context.Floors
                .Include(f => f.Building)
                .Include(f => f.Rooms)
                .ToListAsync();

            return Ok(floors);
        }
    }
}
