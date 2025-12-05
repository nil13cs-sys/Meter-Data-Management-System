using MDMS.Models;

namespace MDMS.Data.Repositories
{
    public interface IFeeder
    {
        public Task<IEnumerable<string>> GetAllAsync(string substation);
        public Task<Feeder> CreateAsync(Feeder feeder);
    }
}
