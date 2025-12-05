using MDMS.Models;

namespace MDMS.Data.Repositories
{
    public interface IUser
    {
        public Task<IEnumerable<UserDTO>> GetAllAsync();
        public Task<IEnumerable<UserDTO>> GetByRoleAsync(string role);
        public Task<IEnumerable<UserDTO>> GetByUserIdAsync(string userid);
        public Task<UserDTO> GetByNameAsync(string name);

        public Task<User> CreateAsync(User user);
        public Task<UserDTO> UpdateAsync(string userId, UserDTO user);
        public Task<bool> DeleteAsync(string userId); 
    }
}
