using MDMS.Models;
using Microsoft.EntityFrameworkCore;

namespace MDMS.Data.Repository
{
    public class TariffSlabRepo : ITariffSlab
    {
        public readonly MdmsContext mdmsContext;

        public TariffSlabRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }

        public async Task<TariffSlab> CreateAsync(TariffSlab tariffSlab)
        {
            await mdmsContext.AddAsync(tariffSlab);
            await mdmsContext.SaveChangesAsync();
            return tariffSlab;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await mdmsContext.TariffSlabs.FindAsync(id);
            if (entity == null)
                return false;

            mdmsContext.Remove(entity);
            await mdmsContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TariffSlab>> GetAllAsync()
        {
            var tarrifSlabs = await mdmsContext.TariffSlabs.ToListAsync();
            return tarrifSlabs;
        }

        public async Task<IEnumerable<TariffSlab>> GetBYTariffTypeAsync(int id)
        {
            
            return await mdmsContext.TariffSlabs
                .Where(ts => ts.TariffId == id)
                .ToListAsync();
        }

    }
}
