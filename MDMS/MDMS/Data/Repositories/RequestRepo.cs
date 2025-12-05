
using MDMS.Models;
using Microsoft.EntityFrameworkCore;

namespace MDMS.Data.Repositories
{
    public class RequestRepo : IRequest
    {
        public readonly MdmsContext _context;

        public RequestRepo(MdmsContext context)
        {
            _context = context;
        }
        public async Task<Request> ChangeRequestStatusAsync(int RequestId, string status)
        {
            var existingRequest = await _context.Requests.FindAsync(RequestId);

            if (existingRequest == null)
            {
                throw new ArgumentException($"Request with ID {RequestId} not found");
            }

            existingRequest.Status = status; 

            await _context.SaveChangesAsync();

            return existingRequest;

        }

        public async Task<Request> CreateRequestAsync(Request request)
        {
            await _context.AddAsync(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<IEnumerable<Request>> GetAllAsync()
        {
            var requests = await _context.Requests.ToListAsync();
            return requests;
        }

        public async Task<IEnumerable<Request>> GetByConsumerId(long ConsumerId)
        {
            var Request = await _context.Requests.Where(r => r.ConsumerId == ConsumerId).ToListAsync();
            return Request;
        }
    }
}

