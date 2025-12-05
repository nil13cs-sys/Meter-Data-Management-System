using MDMS.Models;

namespace MDMS.Data.Repository
{
    public interface ITariffSlab
    {
        public Task<IEnumerable<TariffSlab>> GetAllAsync();

        public Task<IEnumerable<TariffSlab>> GetBYTariffTypeAsync(int id);
        public Task<TariffSlab> CreateAsync(TariffSlab tariffSlab);
        public Task<bool> DeleteAsync(int id);
    }
}
