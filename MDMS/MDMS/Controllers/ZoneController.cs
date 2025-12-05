using MDMS.Data.Repositories;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ZoneController : ControllerBase
    {
        public readonly IZone _zone;

        public ZoneController(IZone zone)
        {
            _zone = zone;
        }

        [HttpGet("GetAllZones")]
        public async Task<IActionResult> GetAllZones()
        {
            var zones = await _zone.GetAllAsync();
            return Ok(zones);
        }


        [HttpPost("CreateZones")]
        public async Task<IActionResult> CreateZone([FromBody] Zone zone)
        {
            if (zone == null)
                return BadRequest("Invalid Zone data.");

            var newzone = await _zone.CreateAsync(zone);
            return Ok(newzone);
        }


    }
}
