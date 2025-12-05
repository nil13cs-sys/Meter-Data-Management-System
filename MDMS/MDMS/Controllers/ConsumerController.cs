using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Authorization;
using MDMS.Data.Repositories;
using MDMS.Models;

namespace MDMS.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ConsumerController : ControllerBase
    {
        public readonly IConsumer _consumer;

        public ConsumerController(IConsumer consumer)
        {
            _consumer = consumer;
        }

        [HttpGet("GetAllConsumers")]
        public async Task<IActionResult> GetAllConsumers()
        {
            var consumers = await _consumer.GetAllAsync();
            return Ok(consumers);
        }

        [HttpGet("GetByUserId/{userid}")]
        public async Task<IActionResult> GetConsumerByUserId(string userid)
        {
            var consumer = await _consumer.GetByUserIdAsync(userid);
            if (consumer == null)
                return NotFound($"consumer with userid: {userid} not found.");

            return Ok(consumer);
        }

        [HttpGet("GetByName/{name}")]
        public async Task<IActionResult> GetConsumerByName(string name)
        {
            var consumer = await _consumer.GetByNameAsync(name);
            if (consumer == null)
                return NotFound($"consumer with name: {name} not found.");

            return Ok(consumer);
        }

        [HttpGet("GetByStatus/{status}")]
        public async Task<IActionResult> GetConsumerByStatus(string status)
        {
            var consumer = await _consumer.GetByStatusAsync(status);
            if (consumer == null)
                return NotFound($"consumer with status: {status} not found.");

            return Ok(consumer);
        }

        [HttpGet("GetById/{consumerId}")]
        public async Task<IActionResult> GetConsumerById(long consumerId)
        {
            var consumer = await _consumer.GetByIdAsync(consumerId);
            if (consumer == null)
                return NotFound($"consumer with ID: {consumerId} not found.");

            return Ok(consumer);
        }

        [HttpPost("CreateConsumer")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateConsumer([FromBody] Consumer consumer)
        {
            if (consumer == null)
                return BadRequest("Invalid Consumer data.");

            var addedConsumer = await _consumer.CreateAsync(consumer);
            return Ok(addedConsumer);
        }

        [HttpPut("UpdateConsumer/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateConsumer(long id, [FromBody] Consumer consumer)
        {
            if (consumer == null || id != consumer.ConsumerId)
                return BadRequest("Consumer ID mismatch.");

            var updatedConsumer = await _consumer.UpdateAsync(id, consumer);
            if (updatedConsumer == null)
                return NotFound($"Consumer with ID {id} not found.");

            return Ok(updatedConsumer);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteConsumer(long id)
        {
            var deletedConsumer = await _consumer.DeleteAsync(id);
            if (deletedConsumer == null)
                return NotFound($"Consumer with ID {id} not found.");

            return Ok(deletedConsumer);
        }

    }
}