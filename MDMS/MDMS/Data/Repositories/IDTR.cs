using MDMS.Models;

namespace MDMS.Data.Repositories
{
    public interface IDTR
    {
        public Task<IEnumerable<string>> GetAllAsync(string feeder);
        public Task<Dtr> CreateAsync(Dtr dtr);
    }
}
