using MDMS.Models;

namespace MDMS.Data.Repositories
{
    public interface ISubstation
    {
        public Task<IEnumerable<string>> GetAllAsync(string zone);
        public Task<Substation> CreateAsync(Substation substation);
    }
}
