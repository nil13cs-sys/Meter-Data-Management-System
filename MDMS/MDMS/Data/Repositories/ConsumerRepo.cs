using MDMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace MDMS.Data.Repositories
{
    public class ConsumerRepo : IConsumer
    {
        public readonly MdmsContext mdmsContext;

        public ConsumerRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }

        public async Task<Consumer> CreateAsync(Consumer consumer)
        {
            await mdmsContext.AddAsync(consumer);
            await mdmsContext.SaveChangesAsync();
            return consumer;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var entity = await mdmsContext.Consumers.FindAsync(id);
            if (entity == null)
                return false;

            mdmsContext.Remove(entity);
            await mdmsContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Consumer>> GetAllAsync()
        {
            var Consumers = await mdmsContext.Consumers.ToListAsync();
            return Consumers;
        }

        public async Task<Consumer> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            name = name.Trim().ToLower();

            return await mdmsContext.Consumers
                .FirstOrDefaultAsync(c => c.Name.ToLower() == name);
        }

        public async Task<List<Consumer>> GetByUserIdAsync(string userid)
        {
            if (string.IsNullOrWhiteSpace(userid))
                return new List<Consumer>();

            userid = userid.Trim().ToLower();

            return await mdmsContext.Consumers
                .Where(c => c.UserId.ToLower().StartsWith(userid))
                .ToListAsync();
        }

        public async Task<IEnumerable<Consumer>> GetByStatusAsync(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return null;

            status = status.Trim().ToLower();

            return await mdmsContext.Consumers
                .Where(c => c.Status.ToLower() == status).ToListAsync(); ;
        }

        public async Task<Consumer> GetByIdAsync(long consumerId)
        {
            return await mdmsContext.Consumers.FindAsync(consumerId);
        }

        public async Task<Consumer> UpdateAsync(long id, Consumer consumer)
        {
            var existing = await mdmsContext.Consumers.FindAsync(id);
            if (existing == null)
                return null;

            mdmsContext.Entry(existing).CurrentValues.SetValues(consumer);

            await mdmsContext.SaveChangesAsync();
            return existing;
        }



    }
}