using EnergyDashboard.Api.Data;
using EnergyDashboard.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnergyDashboard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BuildingsController : ControllerBase
    {
        private readonly EnergyContext _context;

        public BuildingsController(EnergyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Building>>> GetBuildings()
        {
            var buildings = await _context.Buildings
                .Include(b => b.Floors)
                    .ThenInclude(f => f.Rooms)
                .ToListAsync();

            return Ok(buildings);
        }
    }
}




/*    
 using => bedeutet Ich möchte etwas von dort verwenden
 Data => für den DBContext
 Model => für Bulding, Room,Device etc
 MVC => für Controller
EntityFranework => für Datenbankzugriffe

[ApiController]
sagt ASP.NET: Das ist Web_API_Controller 

[Route("api/[controller]")]

 erzeugt automatisch URL:
/api/buildings

class BuildingsController : ControllerBase
Controller ist eine klasse
Controller bringt Methoden wie OK(), BadRequest usw 

_context ist der Zugriff auf die Datenbank
ASP.NET gibt die ihn automatisch per dependency injection

HttpGET => Methode wird aufgerufen bei GET/api/buildings
async => Method is asynchorn 
ActionResult<IEnummerable<Building>> => Rückgabe ist Liste von Building



EF Core Query
var buildings = await _context.Building
.Include(b => b.Floors)
 .ThenIncludes(f => f.Rooms)
 ToListAsync();


_context.Building  => Tabelle Building
Include => Hole auch Floor
ThenInclude => Hole auch Rooms zu den Floors
ToListAsync() => Ergebnis als Liste zurück




 */