using MDMS.Models;
using Microsoft.EntityFrameworkCore;

namespace MDMS.Data.Repositories
{
    public class TariffRepo : ITariff
    {
        MdmsContext mdmsContext;

        public TariffRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }
        public async Task<IEnumerable<Tariff>> GetAllAsync()
        {
            var tariffs = await mdmsContext.Tariffs.ToListAsync();

            return tariffs;
        }
        public async Task<Tariff> CreateAsync(Tariff tariff)
        {
            await mdmsContext.AddAsync(tariff);
            await mdmsContext.SaveChangesAsync();
            return tariff;

        }
    }
}
