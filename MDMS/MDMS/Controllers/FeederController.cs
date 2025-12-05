using MDMS.Data.Repositories;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FeederController : ControllerBase
    {
        public readonly IFeeder _feeder;

        public FeederController(IFeeder feeder)
        {
            _feeder = feeder;
        }

        [HttpGet("GetAllFeeders/{substation}")]
        public async Task<IActionResult> GetAllFeeders(string substation)
        {
            var feeders = await _feeder.GetAllAsync(substation);
            return Ok(feeders);
        }

        [HttpPost("CreateFeeder")]
        public async Task<IActionResult> CreateFeeder([FromBody] Feeder feeder)
        {
            if (feeder == null)
                return BadRequest("Invalid Feeder data.");

            var newFeeder = await _feeder.CreateAsync(feeder);
            return Ok(newFeeder);
        }
    }
}