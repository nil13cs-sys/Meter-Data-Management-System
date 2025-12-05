using MDMS.Models;

namespace MDMS.Data.Repositories
{
    public interface IConsumer
    {
        
        public Task<IEnumerable<Consumer>> GetAllAsync();
        public Task<Consumer> GetByIdAsync(long consumerId);

        public Task<List<Consumer>> GetByUserIdAsync(string userid);

        public Task<Consumer> GetByNameAsync(string name);
        public Task<IEnumerable<Consumer>> GetByStatusAsync(string status);

        public Task<Consumer> CreateAsync(Consumer consumer);
        public Task<Consumer> UpdateAsync(long id, Consumer consumer);
        public Task<bool> DeleteAsync(long id);
    }
}
