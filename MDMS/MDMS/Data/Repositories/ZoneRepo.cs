using MDMS.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace MDMS.Data.Repositories
{
    public class ZoneRepo : IZone
    {
        MdmsContext mdmsContext;

        public ZoneRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }
        public async Task<IEnumerable<string>> GetAllAsync()
        {
            var zones = await mdmsContext.Zones
                .Select(z => z.Zone1)
                .Distinct()
                .ToListAsync();
            return zones;
        }
        public async Task<Zone> CreateAsync(Zone zone)
        {
            await mdmsContext.AddAsync(zone);
            await mdmsContext.SaveChangesAsync();
            return zone;
            
        }

        
    }
}
