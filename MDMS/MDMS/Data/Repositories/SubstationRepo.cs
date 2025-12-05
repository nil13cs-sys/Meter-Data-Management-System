using MDMS.Models;
using Microsoft.EntityFrameworkCore;

namespace MDMS.Data.Repositories
{
    public class SubstationRepo : ISubstation
    {
        MdmsContext mdmsContext;

        public SubstationRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }
        public async Task<IEnumerable<string>> GetAllAsync(string zone)
        {
            var substations = await mdmsContext.Substations
                .Where(s => s.Zone == zone)
                .Select(s => s.Substation1)
                .Distinct()
                .ToListAsync();

            return substations;
        }
        public async Task<Substation> CreateAsync(Substation substation)
        {
            await mdmsContext.AddAsync(substation);
            await mdmsContext.SaveChangesAsync();
            return substation;

        }

    }
}
