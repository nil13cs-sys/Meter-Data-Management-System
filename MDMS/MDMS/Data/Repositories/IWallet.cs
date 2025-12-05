using MDMS.Models;
using System.Data.SqlTypes;

namespace MDMS.Data.Repositories
{
    public interface IWallet
    {
        public Task<decimal> GetByUserIdAsync(string id);
        public Task<bool> AddByUserIdAsync(string userId,decimal amount);

        public Task<bool> UpdateByUserIdAsync(string userId, decimal amount);

        public Task<bool> CreateWallet(Wallet wallet);

    }
}
