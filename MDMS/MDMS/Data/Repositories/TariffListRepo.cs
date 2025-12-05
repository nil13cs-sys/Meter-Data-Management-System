using MDMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace MDMS.Data.Repository
{
    public class TariffListRepo : ITariffList
    {
        public readonly MdmsContext mdmsContext;

        public TariffListRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }

        public async Task<TariffList> CreateAsync(TariffList tariff)
        {
            await mdmsContext.AddAsync(tariff);
            await mdmsContext.SaveChangesAsync();
            return tariff;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await mdmsContext.TariffLists.FindAsync(id);
            if (entity == null)
                return false;

            mdmsContext.Remove(entity);
            await mdmsContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TariffList>> GetAllAsync()
        {
            var tarrifList = await mdmsContext.TariffLists.ToListAsync();
            return tarrifList;
        }


        public async Task<decimal> TaxRateAsync(string date, string name)
        {
            // Validate input parameters
            if (string.IsNullOrWhiteSpace(date))
                throw new ArgumentException("Date cannot be null or empty", nameof(date));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty", nameof(name));

            // Parse the input date string (format: "YYYY-MM")
            if (!DateTime.TryParseExact(date + "-01", "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime inputDate))
            {
                throw new ArgumentException("Invalid date format. Use YYYY-MM format.", nameof(date));
            }

            DateOnly targetDate = DateOnly.FromDateTime(inputDate);

            try
            {
                // Query for exact match - tariff with matching name and date within effective range
                var exactMatch = await mdmsContext.TariffLists
                    .Where(t => t.Name.ToLower() == name.ToLower()) // Case-insensitive comparison
                    .Where(t => targetDate >= t.EffectiveFrom && targetDate <= t.EffectiveTo)
                    .Select(t => new { t.TaxRate, t.EffectiveFrom, t.EffectiveTo })
                    .FirstOrDefaultAsync();

                if (exactMatch != null)
                {
                    return exactMatch.TaxRate;
                }

                // If no tariff found with the given name
                throw new InvalidOperationException($"No tariff found with name '{name}'");
            }
            catch (DbUpdateException dbEx)
            {
                // Handle database-specific exceptions
                throw new InvalidOperationException("Database error occurred while retrieving tax rate", dbEx);
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                throw new InvalidOperationException("Error retrieving tax rate", ex);
            }
        }

    }
}
