using MDMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace MDMS.Data.Repositories
{
    public class WalletRepo : IWallet
    {
        MdmsContext mdmsContext;

        public WalletRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }
        public async Task<decimal> GetByUserIdAsync(string id)
        {
            var wallet= await mdmsContext.Wallets.Where(w=>w.UserId==id).FirstOrDefaultAsync();

            if (wallet == null) {
                return 0;
            }

            return wallet.Wallet1;
        }

        public async Task<bool> AddByUserIdAsync(string userId, decimal amount)
        {
            var existingWallet = await mdmsContext.Wallets.Where(w => w.UserId == userId).FirstOrDefaultAsync();
            if (existingWallet == null)
            {
                return false;
            }
            existingWallet.Wallet1 += amount;
            mdmsContext.SaveChanges();
            return true;
        }


        public async Task<bool> UpdateByUserIdAsync(string userId, decimal amount)
        {
            var existingWallet = await mdmsContext.Wallets.Where(w => w.UserId == userId).FirstOrDefaultAsync();
            if (existingWallet == null)
            {
                return false;
            }
            existingWallet.Wallet1 = amount;
            mdmsContext.SaveChanges();
            return true;
        }

        public async Task<bool> CreateWallet(Wallet wallet)
        {
            await mdmsContext.AddAsync(wallet);
            await mdmsContext.SaveChangesAsync();
            return true;
        }
    }
}
