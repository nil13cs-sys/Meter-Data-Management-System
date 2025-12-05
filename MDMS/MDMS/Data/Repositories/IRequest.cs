using MDMS.Models;

namespace MDMS.Data.Repositories
{
    public interface IRequest
    {
        public Task<IEnumerable<Request>> GetAllAsync();
        public Task<Request> ChangeRequestStatusAsync(int RequestId, string status);
        public Task<Request> CreateRequestAsync(Request request);

        public Task<IEnumerable<Request>> GetByConsumerId(long ConsumerId);

    }
}
