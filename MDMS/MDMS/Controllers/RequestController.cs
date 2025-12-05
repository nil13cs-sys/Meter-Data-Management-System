using MDMS.Data.Repositories;
using MDMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    
    public class RequestController : ControllerBase
    {
        public readonly IRequest _request;
        public RequestController(IRequest request)
        {
            _request = request;
        }

        [HttpGet("GetAllRequests")]
        public async Task<IActionResult> GetAllRequests() { 
            var Requests = await _request.GetAllAsync();
            return Ok(Requests);
        }


        [HttpGet("GetRequestsByConsumerId/{consumerId}")]
        public async Task<IActionResult> GetRequestsByConsumerId(long consumerId)
        {
            var RequestsByConsumerId = await _request.GetByConsumerId(consumerId);
            return Ok(RequestsByConsumerId);
        }

        [HttpPost("CreateRequest")]
        public async Task<IActionResult> CreateRequest(Request request)
        {
            var CreateRequest = await _request.CreateRequestAsync(request);
            return Ok(CreateRequest);
        }

        [HttpPut("UpdateStatus/{RequestId}/{status}")]
        public async Task<IActionResult> UpdateStatus(int RequestId, string status)
        {
            var UpdateRequestStatus = await _request.ChangeRequestStatusAsync(RequestId, status);
            return Ok(UpdateRequestStatus);
        }
    }
}
