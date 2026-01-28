using EnergyDashboard.Api.Data;
using EnergyDashboard.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnergyDashboard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertsController : ControllerBase
    {
        private readonly EnergyContext _context;

        public AlertsController(EnergyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Alert>>> GetAlerts()
        {
            var alerts = await _context.Alerts
                .Include(a => a.Room)
                    .ThenInclude(r => r.Floor)
                        .ThenInclude(f => f.Building)
                .ToListAsync();

            return Ok(alerts);
        }
    }
}
