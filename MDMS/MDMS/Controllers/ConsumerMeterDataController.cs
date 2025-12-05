using MDMS.Data.Repository;
using MDMS.Models;
using MDMS.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ConsumerMeterDataController : ControllerBase
    {
        public readonly IConsumerMeterData _ConsumerMeterData;

        public ConsumerMeterDataController(IConsumerMeterData consumer)
        {
            _ConsumerMeterData = consumer;
        }

        [HttpGet("ConsumerMeterData/{id}")]
        public async Task<IActionResult> GetAllConsumerdata(long id)
        {
            var ConsumerMeterData = await _ConsumerMeterData.GetAllByConsumerAsync(id);
            return Ok(ConsumerMeterData);
        }

        [HttpGet("ConsumerMeterDataByMeterSerial/{MeterSerialNo}/{ConsumerId}")]
        public async Task<IActionResult> GetAllConsumerMeterDataByMeterSerial(string MeterSerialNo, long ConsumerId)
        {
            var ConsumerMeterDataByMeterSerial = await _ConsumerMeterData.GetByMeterSerialNoAsync(MeterSerialNo, ConsumerId);
            return Ok(ConsumerMeterDataByMeterSerial);
        }

        [HttpGet("ConsumerMeterDataByDate/{Date}/{ConsumerId}")]
        public async Task<IActionResult> GetAllConsumerMeterDataByDate(DateOnly Date, long ConsumerId)
        {
            var ConsumerMeterDataByDate = await _ConsumerMeterData.GetByDateAsync(Date, ConsumerId);
            return Ok(ConsumerMeterDataByDate);
        }
    }
}
