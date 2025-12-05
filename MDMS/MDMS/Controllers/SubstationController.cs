using MDMS.Data.Repositories;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class SubstationController : ControllerBase
    {
        public readonly ISubstation _substation;

        public SubstationController(ISubstation substation)
        {
            _substation = substation;
        }

        [HttpGet("GetAllSubstations/{zone}")]
        public async Task<IActionResult> GetAllSubstations(string zone)
        {
            var substations = await _substation.GetAllAsync(zone);
            return Ok(substations);
        }

        [HttpPost("CreateSubstation")]
        public async Task<IActionResult> CreateSubstation([FromBody] Substation substation)
        {
            if (substation == null)
                return BadRequest("Invalid Substation data.");

            var newSubstation = await _substation.CreateAsync(substation);
            return Ok(newSubstation);
        }
    }
}