using MDMS.Models;

namespace MDMS.Data.Repository
{
    public interface IBilling
    {
        public Task<IEnumerable<Billing>> GetAllAsync();
        public Task<IEnumerable<Billing>> GetAllBillsAsync(long ConsumerId);
        public Task<IEnumerable<Billing>> GetByMonthAsync(string Date, long ConsumerId);
        public Task<IEnumerable<Billing>> GetByMeterSerialNoAsync(string MeterSerialNo, long ConsumerId);

        public Task<IEnumerable<Billing>> GetByMeterSerialNoAndMonthAsync(string MeterSerialNo, string Date, long ConsumerId);

        public Task<bool> UpdateMeterSerialNoAndMonthAsync(string MeterSerialNo, string Date, long ConsumerId);

    }
}
