using Microsoft.AspNetCore.Mvc;

namespace EnergyDashboard.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Backend läuft ✅");
    }
}
