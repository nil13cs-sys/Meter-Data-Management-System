


using MDMS.Data.Repositories;
using MDMS.Data.Repository;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace MDMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BillingController : ControllerBase
    {
        public readonly IBilling _Billing;
        private readonly IConfiguration _configuration;

        public BillingController(IBilling Billing, IConfiguration configuration)
        {
            _Billing = Billing;
            _configuration = configuration;
        }

        [HttpGet("BillData")]
        public async Task<IActionResult> GetAllConsumerdata()
        {
            var BillData = await _Billing.GetAllAsync();
            return Ok(BillData);
        }

        [HttpGet("BillData/{id}")]
        public async Task<IActionResult> GetAllConsumerdata(long id)
        {
            var BillData = await _Billing.GetAllBillsAsync(id);
            return Ok(BillData);
        }

        [HttpGet("BillDataByMeterSerial/{MeterSerialNo}/{ConsumerId}")]
        public async Task<IActionResult> GetAllBillDataaByMeterSerial(string MeterSerialNo, long ConsumerId)
        {
            var BillDataByMeterSerial = await _Billing.GetByMeterSerialNoAsync(MeterSerialNo, ConsumerId);
            return Ok(BillDataByMeterSerial);
        }

        [HttpGet("BillDataDataByMonth/{Month}/{ConsumerId}")]
        public async Task<IActionResult> GetAllBillDataDataByMonth(string Month, long ConsumerId)
        {
            var BillDataDataByMonth = await _Billing.GetByMonthAsync(Month, ConsumerId);
            return Ok(BillDataDataByMonth);
        }

        [HttpGet("BillByMeterSerialNoAndMonth/{Month}/{ConsumerId}/{MeterSerialNo}")]
        public async Task<IActionResult> GetByMeterSerialNoAndMonthAsync(string Month, long ConsumerId, string MeterSerialNo)
        {
            var BillByMeterSerialNoAndMonth = await _Billing.GetByMeterSerialNoAndMonthAsync(MeterSerialNo, Month, ConsumerId);
            return Ok(BillByMeterSerialNoAndMonth);
        }

        [HttpPut("ChangeStatus/{Month}/{ConsumerId}/{MeterSerialNo}")]
        public async Task<IActionResult> ChangeStatus(string Month, long ConsumerId, string MeterSerialNo)
        {
            var StatusChanged = await _Billing.UpdateMeterSerialNoAndMonthAsync(MeterSerialNo, Month, ConsumerId);
            return Ok(StatusChanged);
        }

        [HttpPost("GenerateMonthlyBills")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GenerateMonthlyBills([FromBody] GenerateBillsRequest request)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(request.TargetMonth) || !Regex.IsMatch(request.TargetMonth, @"^\d{4}-\d{2}$"))
                {
                    return BadRequest("Invalid TargetMonth format. Use YYYY-MM format.");
                }

                // Get connection string - using "ConnectionDB" from your appsettings
                var connectionString = _configuration.GetConnectionString("ConnectionDB");

                if (string.IsNullOrEmpty(connectionString))
                {
                    return StatusCode(500, new { error = "Database connection string not found." });
                }

                // Execute stored procedure
                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand("GenerateMonthlyBills", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@TargetMonth", request.TargetMonth);

                        await command.ExecuteNonQueryAsync();
                    }
                }

                return Ok(new { message = $"Bills generated successfully for {request.TargetMonth}" });
            }
            catch (SqlException sqlEx)
            {
                return BadRequest(new { error = sqlEx.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"An error occurred while generating bills: {ex.Message}" });
            }
        }
    }

    public class GenerateBillsRequest
    {
        public string TargetMonth { get; set; }
    }
}
