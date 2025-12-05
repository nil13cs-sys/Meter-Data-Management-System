using MDMS.Data.Repositories;
using MDMS.Data.Repository;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MDMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrgUnitController : ControllerBase
    {
        private readonly IOrgUnit _orgUnitRepo;

        public OrgUnitController(IOrgUnit orgUnitRepo)
        {
            _orgUnitRepo = orgUnitRepo;
        }

        [HttpGet("GetAllMeters")]
        public async Task<IActionResult> GetAllMetersAsync()
        {
            var AllMeters = await _orgUnitRepo.GetAllMetersAsync();
            return Ok(AllMeters);
        }

        [HttpGet("GetMeterByMeterSerialNo/{meterSerial}")]
        public async Task<IActionResult> GetMeterBySerialAsync(string meterSerial)
        {
            var meters = await _orgUnitRepo.GetMeter(meterSerial);
            return Ok(meters);
        }


        [HttpGet("GetAllZones")]
        public async Task<IActionResult> GetAllZonesAsync()
        {
            var AllZones = await _orgUnitRepo.GetAllZonesAsync();
            return Ok(AllZones);
        }

        [HttpGet("GetDTRsByFeeder/{zone}/{substation}/{feeder}")]
        public async Task<IActionResult> getDTRsByFeederAsync(string zone, string substation, string feeder)
        {
            var DTRsByFeeder = await _orgUnitRepo.GetDTRsByFeederAsync(zone, substation, feeder);
            return Ok(DTRsByFeeder);
        }

        [HttpGet("GetFeedersBySubstation/{zone}/{substation}")]
        public async Task<IActionResult> GetFeedersBySubstationAsync(string zone, string substation)
        {
            var FeedersBySubstation = await _orgUnitRepo.GetFeedersBySubstationAsync(zone, substation);
            return Ok(FeedersBySubstation);
        }

        [HttpGet("GetMetersByAllFilters/{zone}/{substation}/{feeder}/{dtr}")]
        public async Task<IActionResult> GetMetersByAllFiltersAsync(string zone, string substation, string feeder, string dtr)
        {
            var MetersByAllFilters = await _orgUnitRepo.GetMetersByAllFiltersAsync(zone, substation, feeder, dtr);
            return Ok(MetersByAllFilters);
        }

        [HttpGet("GetMetersByZoneAndSubstation/{zone}/{substation}")]
        public async Task<IActionResult> GetMetersByZoneAndSubstationAsync(string zone, string substation)
        {
            var MetersByZoneAndSubstation = await _orgUnitRepo.GetMetersByZoneAndSubstationAsync(zone, substation);
            return Ok(MetersByZoneAndSubstation);
        }

        [HttpGet("GetMetersByZone/{zone}")]
        public async Task<IActionResult> GetMetersByZoneAsync(string zone)
        {
            var MetersByZone = await _orgUnitRepo.GetMetersByZoneAsync(zone);
            return Ok(MetersByZone);
        }

        [HttpGet("GetMetersByZoneSubstationAndFeeder/{zone}/{substation}/{feeder}")]
        public async Task<IActionResult> GetMetersByZoneSubstationAndFeederAsync(string zone, string substation, string feeder)
        {
            var MetersByZoneSubstationAndFeeder = await _orgUnitRepo.GetMetersByZoneSubstationAndFeederAsync(zone, substation, feeder);
            return Ok(MetersByZoneSubstationAndFeeder);
        }

        [HttpGet("GetSubstationsByZone/{zone}")]
        public async Task<IActionResult> GetSubstationsByZoneAsync(string zone)
        {
            var SubstationsByZone = await _orgUnitRepo.GetSubstationsByZoneAsync(zone);
            return Ok(SubstationsByZone);
        }

        [HttpPost("CreateOrgHierarchy")]
        public async Task<IActionResult> CreateOrg([FromBody] OrgUnitDTO orgunitdto)
        {
            if (orgunitdto == null)
                return BadRequest("Invalid Org data.");

            var addedOrg = await _orgUnitRepo.CreateAsync(orgunitdto);
            return Ok(addedOrg);
        }

    }
}