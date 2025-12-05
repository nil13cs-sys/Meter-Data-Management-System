using MDMS.Data.Repositories;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TariffController : ControllerBase
    {
        public readonly ITariff _tariff;

        public TariffController(ITariff tariff)
        {
            _tariff = tariff;
        }

        [HttpGet("GetAllTariffs")]
        public async Task<IActionResult> GetAllTariffs()
        {
            var tariffs = await _tariff.GetAllAsync();
            return Ok(tariffs);
        }

        [HttpPost("CreateTariff")]
        public async Task<IActionResult> CreateTariff([FromBody] Tariff tariff)
        {
            if (tariff == null)
                return BadRequest("Invalid Tariff data.");

            var newTariff = await _tariff.CreateAsync(tariff);
            return Ok(newTariff);
        }
    }
}