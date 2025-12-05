using MDMS.Data;
using MDMS.Data.Repository;
using MDMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MDMS.Repository
{
    public class ConsumerMeterDataRepo : IConsumerMeterData
    {
        public readonly MdmsContext mdmsContext;

        public ConsumerMeterDataRepo(MdmsContext _mdmsContext)
        {
            mdmsContext = _mdmsContext;
        }
        public async Task<IEnumerable<ConsumerMeterDatum>> GetAllByConsumerAsync(long ConsumerId)
        {
            var ConsumerData = await mdmsContext.ConsumerMeterData
                .Where(cmd => cmd.ConsumerId == ConsumerId).ToListAsync();
            return ConsumerData;
        }

        public async Task<IEnumerable<ConsumerMeterDatum>> GetByDateAsync(DateOnly Date, long ConsumerId)
        {
            // Apply both filters within the database query
            var ConsumerDataByDate = await mdmsContext.ConsumerMeterData
                .Where(cmd => cmd.ConsumerId == ConsumerId && cmd.DateOfReading == Date)
                .ToListAsync();
            return ConsumerDataByDate;
        }

        public async Task<IEnumerable<ConsumerMeterDatum>> GetByMeterSerialNoAsync(string MeterSerialNo, long ConsumerId)
        {
            var ConsumerDataByMeterSerialNo = await mdmsContext.ConsumerMeterData
                .Where(cmd => cmd.ConsumerId == ConsumerId && cmd.MeterSerialNo == MeterSerialNo)
                .ToListAsync();
            return ConsumerDataByMeterSerialNo;
        }
    }
}
