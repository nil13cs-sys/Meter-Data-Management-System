using MDMS.Models;

namespace MDMS.Data.Repositories
{
    public interface ITariff
    {
        public Task<IEnumerable<Tariff>> GetAllAsync();
        public Task<Tariff> CreateAsync(Tariff tariff);
    }
}
