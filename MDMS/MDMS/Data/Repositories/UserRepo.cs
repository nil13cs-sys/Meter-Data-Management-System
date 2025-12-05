using MDMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace MDMS.Data.Repositories
{
    public class UserRepo : IUser
    {
        private readonly MdmsContext _mdmsContext;

        public UserRepo(MdmsContext mdmsContext)
        {
            _mdmsContext = mdmsContext;
        }

        public async Task<IEnumerable<UserDTO>> GetAllAsync()
        {
            var users = await _mdmsContext.Users
                .Select(u => new UserDTO
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Role = u.Role
                })
                .ToListAsync();

            return users;
        }

        public async Task<IEnumerable<UserDTO>> GetByRoleAsync(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return new List<UserDTO>();

            role = role.Trim().ToLower();

            var users = await _mdmsContext.Users
                .Where(u => u.Role.ToLower() == role)
                .Select(u => new UserDTO
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Role = u.Role
                })
                .ToListAsync();

            return users;
        }

        public async Task<IEnumerable<UserDTO>> GetByUserIdAsync(string userid)
        {
            if (string.IsNullOrWhiteSpace(userid))
                return new List<UserDTO>();

            userid = userid.Trim().ToLower();

            var users = await _mdmsContext.Users
                .Where(u => u.UserId.ToLower().Contains(userid))
                .Select(u => new UserDTO
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Role = u.Role
                })
                .ToListAsync();

            return users;
        }


        public async Task<UserDTO> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            name = name.Trim().ToLower();

            var user = await _mdmsContext.Users
                .Where(u => u.UserName.ToLower() == name)
                .Select(u => new UserDTO
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Role = u.Role
                    
                })
                .FirstOrDefaultAsync();

            return user;
        }

        

        public async Task<UserDTO> UpdateAsync(string userId, UserDTO userDTO)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            var existingUser = await _mdmsContext.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (existingUser == null)
                return null;

            // Update only the allowed properties (excluding Password and UserId)
            existingUser.UserName = userDTO.UserName;
            existingUser.Role = userDTO.Role;
            

            await _mdmsContext.SaveChangesAsync();

            return new UserDTO
            {
                UserId = existingUser.UserId,
                UserName = existingUser.UserName,
                Role = existingUser.Role
            };
        }

        public async Task<bool> DeleteAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return false;

            var user = await _mdmsContext.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                return false;

            _mdmsContext.Users.Remove(user);
            await _mdmsContext.SaveChangesAsync();
            return true;
        }


        public async Task<User> CreateAsync(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            // Check if user already exists
            var existingUser = await _mdmsContext.Users
                .FirstOrDefaultAsync(u => u.UserId == user.UserId);

            if (existingUser != null)
                throw new InvalidOperationException($"User with ID {user.UserId} already exists.");

            // Add the new user
            _mdmsContext.Users.Add(user);
            await _mdmsContext.SaveChangesAsync();

            return user;
        }


    }
}
