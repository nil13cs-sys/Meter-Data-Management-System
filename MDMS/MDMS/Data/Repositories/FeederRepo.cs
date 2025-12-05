using MDMS.Models;
using Microsoft.EntityFrameworkCore;

namespace MDMS.Data.Repositories
{
    public class FeederRepo : IFeeder
    {
        MdmsContext mdmsContext;

        public FeederRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }
        public async Task<IEnumerable<string>> GetAllAsync(string substation)
        {
            var feeders = await mdmsContext.Feeders
                .Where(s => s.Substation == substation)
                .Select(s => s.Feeder1)
                .Distinct()
                .ToListAsync();

            return feeders;
        }
        public async Task<Feeder> CreateAsync(Feeder feeder)
        {
            await mdmsContext.AddAsync(feeder);
            await mdmsContext.SaveChangesAsync();
            return feeder;

        }
    }
}
