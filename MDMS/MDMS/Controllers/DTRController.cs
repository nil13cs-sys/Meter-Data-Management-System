using MDMS.Data.Repositories;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DTRController : ControllerBase
    {
        public readonly IDTR _dtr;

        public DTRController(IDTR dtr)
        {
            _dtr = dtr;
        }

        [HttpGet("GetAllDTRs/{feeder}")]
        public async Task<IActionResult> GetAllDTRs(string feeder)
        {
            var dtrs = await _dtr.GetAllAsync(feeder);
            return Ok(dtrs);
        }

        [HttpPost("CreateDTR")]
        public async Task<IActionResult> CreateDTR([FromBody] Dtr dtr)
        {
            if (dtr == null)
                return BadRequest("Invalid DTR data.");

            var newDTR = await _dtr.CreateAsync(dtr);
            return Ok(newDTR);
        }
    }
}