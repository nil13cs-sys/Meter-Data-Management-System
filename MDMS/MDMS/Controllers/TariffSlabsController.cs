using MDMS.Data.Repository;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TariffSlabsController : ControllerBase
    {
        public readonly ITariffSlab _TariffSlabs;

        public TariffSlabsController(ITariffSlab TariffSlabs)
        {
            _TariffSlabs = TariffSlabs;
        }

        [HttpGet("GetAllTariffSlabs")]
        public async Task<IActionResult> GetAllTariffSlabs()
        {
            var tariffSlabs = await _TariffSlabs.GetAllAsync();
            return Ok(tariffSlabs);
        }

        [HttpGet("GetByTariffType/{id}")]
        public async Task<IActionResult> GetByTariffType(int id)
        {
            var tariffSlabByType = await _TariffSlabs.GetBYTariffTypeAsync(id);
            return Ok(tariffSlabByType);
        }

        [HttpPost("CreateTariffSlabs")]
        public async Task<IActionResult> CreateTariffSlabs([FromBody] TariffSlab tariffSlab)
        {
            if (tariffSlab == null)
                return BadRequest("Invalid Tariff Slab data.");

            var addedTariffSlab = await _TariffSlabs.CreateAsync(tariffSlab);
            return Ok(addedTariffSlab);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteTariffSlab(int id)
        {
            var deletedTariffSlab = await _TariffSlabs.DeleteAsync(id);
            if (deletedTariffSlab == null)
                return NotFound($"Tariff with ID {id} not found.");

            return Ok(deletedTariffSlab);
        }


    }
}
