using MDMS.Models;

namespace MDMS.Data.Repository
{
    public interface ITariffList
    {
        public Task<IEnumerable<TariffList>> GetAllAsync();
        public Task<TariffList> CreateAsync(TariffList tariffList);
        public Task<bool> DeleteAsync(int id);

        public Task<decimal> TaxRateAsync(string date, string name);
    }
}
