using MDMS.Models;

namespace MDMS.Data.Repository
{
    public interface IOrgUnit
    {
        // Dropdown population methods
        public Task<IEnumerable<string>> GetAllZonesAsync();
        public Task<IEnumerable<string>> GetSubstationsByZoneAsync(string zone);
        public Task<IEnumerable<string>> GetFeedersBySubstationAsync(string zone, string substation);
        public Task<IEnumerable<string>> GetDTRsByFeederAsync(string zone, string substation, string feeder);

        // Filtering methods for the table
        public Task<IEnumerable<OrgUnit>> GetAllMetersAsync();
        public Task<IEnumerable<OrgUnit>> GetMetersByZoneAsync(string zone);
        public Task<IEnumerable<OrgUnit>> GetMetersByZoneAndSubstationAsync(string zone, string substation);
        public Task<IEnumerable<OrgUnit>> GetMetersByZoneSubstationAndFeederAsync(string zone, string substation, string feeder);
        public Task<IEnumerable<OrgUnit>> GetMetersByAllFiltersAsync(string zone, string substation, string feeder, string dtr);

        public Task<IEnumerable<OrgUnit>> GetMeter(string meterSerial);

        public Task<OrgUnit> CreateAsync(OrgUnitDTO orgUnitDto);
    }
}
