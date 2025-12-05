using MDMS.Models;

namespace MDMS.Data.Repositories
{
    public interface IZone
    {
        public Task<IEnumerable<string>> GetAllAsync();
        public Task<Zone> CreateAsync(Zone zone);
    }
}
