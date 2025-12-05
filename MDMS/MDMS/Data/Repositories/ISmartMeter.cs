using MDMS.Models;

namespace MDMS.Data.Repositories
{
    public interface ISmartMeter
    {
        public Task<IEnumerable<SmartMeter>> GetAllAsync();
        public Task<List<SmartMeter>> GetByDateAsync(DateOnly date);

        public Task<List<SmartMeter>> GetBySerialAsync(string Serial);
        public Task<List<SmartMeter>> GetByStatusAsync(string status);

        public Task<List<SmartMeter>> GetByConsumerIdAsync(long? consumerId);
        public Task<List<SmartMeter>> GetByCategoryAsync(string category);

        public Task<SmartMeter> CreateAsync(SmartMeter smartMeter);
        public Task<SmartMeter> UpdateAsync(string id, SmartMeter smartMeter);
        public Task<bool> DeleteAsync(string id);

        Task<string> AddMetersFromCsvAsync(List<SmartMeter> meters);
    }
}
