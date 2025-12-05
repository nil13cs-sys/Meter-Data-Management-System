using MDMS.Data.Repository;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TariffListController : ControllerBase
    {
        public readonly ITariffList _Tariff;

        public TariffListController(ITariffList Tariff)
        {
            _Tariff = Tariff;
        }

        [HttpGet("GetAllTariffs")]
        public async Task<IActionResult> GetAllTariffs()
        {
            var tariffs = await _Tariff.GetAllAsync();
            return Ok(tariffs);
        }

        [HttpGet("GetTaxRate/{date}/{name}")]
        public async Task<IActionResult> GetTaxRate(string date,string name)
        {
            var TaxRate = await _Tariff.TaxRateAsync(date,name);
            return Ok(TaxRate);
        }

        [HttpPost("CreateTariff")]
        public async Task<IActionResult> CreateTariff([FromBody] TariffList tariffList)
        {
            if (tariffList == null)
                return BadRequest("Invalid Tariff data.");

            var addedTariff = await _Tariff.CreateAsync(tariffList);
            return Ok(addedTariff);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteTariff(int id)
        {
            var deletedTariff = await _Tariff.DeleteAsync(id);
            if (deletedTariff == null)
                return NotFound($"Tariff with ID {id} not found.");

            return Ok(deletedTariff);
        }
    }
}
