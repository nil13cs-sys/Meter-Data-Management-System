using CsvHelper;
using CsvHelper.Configuration;
using MDMS.Data.Repositories;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Formats.Asn1;
using System.Globalization;

namespace MDMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SmartMeterContoller : ControllerBase
    {
        public readonly ISmartMeter _smartMeter;

        public SmartMeterContoller(ISmartMeter smartMeter)
        {
            _smartMeter = smartMeter;
        }

        [HttpGet("GetAllSmartMeters")]
        public async Task<IActionResult> GetAllSmartMeters()
        {
            var smartMeters = await _smartMeter.GetAllAsync();
            return Ok(smartMeters);
        }

        [HttpGet("GetByDate/{date}")]
        public async Task<IActionResult> GetSmartMetersByDate(DateOnly date)
        {
            var smartMeter = await _smartMeter.GetByDateAsync(date);
            if (smartMeter == null)
                return NotFound($"Smart Meter with Installation Date: {date} not found.");

            return Ok(smartMeter);
        }

        [HttpGet("GetBySerial/{serial}")]
        public async Task<IActionResult> GetSmartMetersBySerial(string serial)
        {
            var smartMeter = await _smartMeter.GetBySerialAsync(serial);
            if (smartMeter == null)
                return NotFound($"Smart Meter with serial: {serial} not found.");

            return Ok(smartMeter);
        }


        [HttpGet("GetByStatus/{status}")]
        public async Task<IActionResult> GetConsumerByStatus(string status)
        {
            var smartMeter = await _smartMeter.GetByStatusAsync(status);
            if (smartMeter == null)
                return NotFound($"Smart Meter with Status: {status} not found.");

            return Ok(smartMeter);
        }

        // New endpoint: Filter by Consumer ID
        [HttpGet("GetByConsumerId/{consumerId}")]
        public async Task<IActionResult> GetSmartMetersByConsumerId(long? consumerId)
        {
            var smartMeter = await _smartMeter.GetByConsumerIdAsync(consumerId);
            if (smartMeter == null || !smartMeter.Any())
                return NotFound($"Smart Meter with Consumer ID: {consumerId} not found.");

            return Ok(smartMeter);
        }

        // New endpoint: Filter by Category
        [HttpGet("GetByCategory/{category}")]
        public async Task<IActionResult> GetSmartMetersByCategory(string category)
        {
            var smartMeter = await _smartMeter.GetByCategoryAsync(category);
            if (smartMeter == null || !smartMeter.Any())
                return NotFound($"Smart Meter with Category: {category} not found.");

            return Ok(smartMeter);
        }

        [HttpPost("CreateSmartMeter")]
        public async Task<IActionResult> CreateSmartMeter([FromBody] SmartMeter smartMeter)
        {
            if (smartMeter == null)
                return BadRequest("Invalid Smart Meter data.");

            var addedsmartMeter = await _smartMeter.CreateAsync(smartMeter);
            return Ok(addedsmartMeter);
        }

        [HttpPut("UpdateSmartMeter/{id}")]

        public async Task<IActionResult> UpdateSmartMeter(string id, [FromBody] SmartMeter smartMeter)
        {
            if (smartMeter == null || id != smartMeter.MeterSerialNo)
                return BadRequest("Smart Meter ID mismatch.");

            var updatedSmartMeter = await _smartMeter.UpdateAsync(id, smartMeter);
            if (updatedSmartMeter == null)
                return NotFound($"Smart Meter with ID {id} not found.");

            return Ok(updatedSmartMeter);
        }

        [HttpDelete("DeleteSmartMeter/{id}")]
        public async Task<IActionResult> DeleteSmartMeter(string id)
        {
            var deletedSmartMeter = await _smartMeter.DeleteAsync(id);
            if (deletedSmartMeter == null)
                return NotFound($"Consumer with ID {id} not found.");

            return Ok(deletedSmartMeter);
        }


        [HttpPost("upload-csv")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMetersCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not selected or is empty.");

            if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Only .csv files are allowed.");

            var metersToAdd = new List<SmartMeter>();

            try
            {
                using (var reader = new StreamReader(file.OpenReadStream()))
                using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null,
                    PrepareHeaderForMatch = args => args.Header.ToLower()
                }))
                {
                    metersToAdd = csv.GetRecords<SmartMeter>().ToList();
                }

                if (!metersToAdd.Any())
                    return BadRequest("The CSV file is empty or could not be parsed.");
            }
            catch (CsvHelperException ex)
            {
                return BadRequest($"Error parsing CSV file. Check headers: {ex.Message}");
            }
            catch (FormatException ex)
            {
                return BadRequest($"Data format error (invalid date/number): {ex.Message}");
            }

            var resultMessage = await _smartMeter.AddMetersFromCsvAsync(metersToAdd);

            if (resultMessage.StartsWith("Error:"))
                return StatusCode(500, resultMessage);

            return Ok(resultMessage);
        }

    }
}