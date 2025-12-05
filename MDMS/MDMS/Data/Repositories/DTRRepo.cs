using MDMS.Models;
using Microsoft.EntityFrameworkCore;

namespace MDMS.Data.Repositories
{
    public class DTRRepo : IDTR
    {
        MdmsContext mdmsContext;

        public DTRRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }
        public async Task<IEnumerable<string>> GetAllAsync(string feeder)
        {
            var dtrs = await mdmsContext.Dtrs
                .Where(s => s.Feeder == feeder)
                .Select(s => s.Dtr1)
                .Distinct()
                .ToListAsync();

            return dtrs;
        }
        public async Task<Dtr> CreateAsync(Dtr dtr)
        {
            await mdmsContext.AddAsync(dtr);
            await mdmsContext.SaveChangesAsync();
            return dtr;

        }
    }
}
