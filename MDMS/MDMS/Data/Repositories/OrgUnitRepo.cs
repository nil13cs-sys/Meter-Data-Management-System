// MDMS.Repository.OrgUnitRepo.cs
using MDMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MDMS.Data.Repository
{
    public class OrgUnitRepo : IOrgUnit
    {
        private readonly MdmsContext _mdmsContext;

        public OrgUnitRepo(MdmsContext mdmsContext)
        {
            _mdmsContext = mdmsContext;
        }

        public async Task<IEnumerable<OrgUnit>> GetAllMetersAsync()
        {
            var orgUnits = await _mdmsContext.OrgUnits.ToListAsync();
            return orgUnits;
        }

        public async Task<IEnumerable<string>> GetAllZonesAsync()
        {
            var zones = await _mdmsContext.OrgUnits
                .Select(ou => ou.Zone)
                .Distinct()
                .OrderBy(zone => zone)
                .ToListAsync();

            return zones;
        }

        public async Task<IEnumerable<string>> GetDTRsByFeederAsync(string zone, string substation, string feeder)
        {
            var DTRs = await _mdmsContext.OrgUnits
                .Where(ou => ou.Zone == zone && ou.Substation == substation && ou.Feeder == feeder)
                .Select(ou => ou.Dtr)
                .Distinct()
                .ToListAsync();

            return DTRs;
        }

        public async Task<IEnumerable<string>> GetFeedersBySubstationAsync(string zone, string substation)
        {
            var Feeders = await _mdmsContext.OrgUnits
                .Where(ou => ou.Zone == zone && ou.Substation == substation)
                .Select(ou => ou.Feeder)
                .Distinct()
                .ToListAsync();

            return Feeders;
        }

        public async Task<IEnumerable<OrgUnit>> GetMetersByAllFiltersAsync(string zone, string substation, string feeder, string dtr)
        {
            var AllFilterMeters = await _mdmsContext.OrgUnits
                .Where(ou => ou.Zone == zone && ou.Substation == substation && ou.Feeder == feeder && ou.Dtr == dtr)
                .ToListAsync();

            return AllFilterMeters;
        }

        public async Task<IEnumerable<OrgUnit>> GetMetersByZoneAndSubstationAsync(string zone, string substation)
        {
            var MetersByZoneAndSubstation = await _mdmsContext.OrgUnits
                .Where(ou => ou.Zone == zone && ou.Substation == substation)
                .ToListAsync();

            return MetersByZoneAndSubstation;
        }

        public async Task<IEnumerable<OrgUnit>> GetMetersByZoneAsync(string zone)
        {
            var MetersByZone = await _mdmsContext.OrgUnits
                .Where(ou => ou.Zone == zone)
                .ToListAsync();

            return MetersByZone;
        }

        public async Task<IEnumerable<OrgUnit>> GetMetersByZoneSubstationAndFeederAsync(string zone, string substation, string feeder)
        {
            var MetersByZoneSubstationAndFeeder = await _mdmsContext.OrgUnits
               .Where(ou => ou.Zone == zone && ou.Substation == substation && ou.Feeder == feeder)
               .ToListAsync();

            return MetersByZoneSubstationAndFeeder;
        }

        public async Task<IEnumerable<string>> GetSubstationsByZoneAsync(string zone)
        {
            var SubstationsByZone = await _mdmsContext.OrgUnits
               .Where(ou => ou.Zone == zone)
                .Select(ou => ou.Substation)
                .Distinct()
                .ToListAsync();


            return SubstationsByZone;
        }

        public async Task<IEnumerable<OrgUnit>> GetMeter(string meterSerial)
        {
            if (string.IsNullOrWhiteSpace(meterSerial))
                return null;

            meterSerial = meterSerial.Trim();

            return await _mdmsContext.OrgUnits
                .Where(c => c.MeterSerialNo.ToLower().StartsWith(meterSerial))
                .ToListAsync();
        }


        

        public async Task<OrgUnit> CreateAsync(OrgUnitDTO orgUnitDto)
        {
            // Convert DTO to Entity
            var orgUnit = new OrgUnit
            {
                MeterSerialNo = orgUnitDto.MeterSerialNo,
                Dtr = orgUnitDto.Dtr,
                Feeder = orgUnitDto.Feeder,
                Substation = orgUnitDto.Substation,
                Zone = orgUnitDto.Zone
            };

            await _mdmsContext.AddAsync(orgUnit);
            await _mdmsContext.SaveChangesAsync();
            return orgUnit;
        }

    }
}
