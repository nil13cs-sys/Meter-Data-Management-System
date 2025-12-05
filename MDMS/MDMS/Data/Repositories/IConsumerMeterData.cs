using MDMS.Models;

namespace MDMS.Data.Repository
{
    public interface IConsumerMeterData
    {
        public Task<IEnumerable<ConsumerMeterDatum>> GetAllByConsumerAsync(long ConsumerId);
        public Task<IEnumerable<ConsumerMeterDatum>> GetByDateAsync(DateOnly Date, long ConsumerId);
        public Task<IEnumerable<ConsumerMeterDatum>> GetByMeterSerialNoAsync(string MeterSerialNo, long ConsumerId);


        //public Task<ConsumerMeterData> CreateAsync(ConsumerMeterData consumerMeterData);
    }
}
