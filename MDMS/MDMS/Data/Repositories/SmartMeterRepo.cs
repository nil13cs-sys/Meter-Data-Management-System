using MDMS.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MDMS.Data.Repositories
{
    public class SmartMeterRepo : ISmartMeter
    {
        public readonly MdmsContext mdmsContext;

        public SmartMeterRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }
        public async Task<SmartMeter> CreateAsync(SmartMeter smartMeter)
        {
            await mdmsContext.AddAsync(smartMeter);
            await mdmsContext.SaveChangesAsync();
            return smartMeter;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var entity = await mdmsContext.SmartMeters.FindAsync(id);
            if (entity == null)
                return false;

            mdmsContext.Remove(entity);
            await mdmsContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<SmartMeter>> GetAllAsync()
        {
            var smartMeters = await mdmsContext.SmartMeters.ToListAsync();
            return smartMeters;
        }

        public async Task<List<SmartMeter>> GetByDateAsync(DateOnly date)
        {
  
            return await mdmsContext.SmartMeters
                .Where(s => s.InstallDate == date).ToListAsync();
        }

        public async Task<List<SmartMeter>> GetBySerialAsync(string serial)
        {
            if (string.IsNullOrWhiteSpace(serial))
                return new List<SmartMeter>();

            serial = serial.Trim().ToLower();

            return await mdmsContext.SmartMeters
                .Where(c => c.MeterSerialNo.ToLower().StartsWith(serial))
                .ToListAsync();
        }

        public async Task<List<SmartMeter>> GetByStatusAsync(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return null;

            status = status.Trim().ToLower();

            return await mdmsContext.SmartMeters
                .Where(s => s.Status.ToLower() == status).ToListAsync(); ;
        }


        public async Task<List<SmartMeter>> GetByConsumerIdAsync(long? consumerId)
        {
            if (consumerId == null)
                return new List<SmartMeter>();

            return await mdmsContext.SmartMeters
                .Where(s => s.ConsumerId == consumerId)
                .ToListAsync();
        }

 
        public async Task<List<SmartMeter>> GetByCategoryAsync(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return new List<SmartMeter>();

            category = category.Trim().ToLower();

            return await mdmsContext.SmartMeters
                .Where(s => s.Category.ToLower() == category)
                .ToListAsync();
        }

        public async Task<SmartMeter> UpdateAsync(string id, SmartMeter smartMeter)
        {
            var existing = await mdmsContext.SmartMeters.FindAsync(id);
            if (existing == null)
                return null;


            mdmsContext.Entry(existing).CurrentValues.SetValues(smartMeter);

            await mdmsContext.SaveChangesAsync();
            return existing;
        }

        public async Task<string> AddMetersFromCsvAsync(List<SmartMeter> meters)
        {
            foreach (var m in meters)
            {
                m.Consumer = null; 
            }

            await mdmsContext.SmartMeters.AddRangeAsync(meters);

            try
            {
                await mdmsContext.SaveChangesAsync();
                return $"Successfully added {meters.Count} new meters.";
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx)
                {
                    if (sqlEx.Number == 2627)
                        return $"Error: Duplicate MeterSerialNo detected.";
                    if (sqlEx.Number == 547 || sqlEx.Number == 515)
                        return $"Error: Data failed database constraints (Foreign Key or NOT NULL violation).";
                }

                return $"A database error occurred while saving: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"An unexpected error occurred: {ex.Message}";
            }
        }
    }
}