using EnergyDashboard.Api.Data;
using EnergyDashboard.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnergyDashboard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController : ControllerBase
    {
        private readonly EnergyContext _context;

        public DevicesController(EnergyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Device>>> GetDevices()
        {
            var devices = await _context.Devices
                .Include(d => d.Room)
                    .ThenInclude(r => r.Floor)
                        .ThenInclude(f => f.Building)
                .ToListAsync();

            return Ok(devices);
        }
    }
}

