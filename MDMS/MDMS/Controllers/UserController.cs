using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MDMS.Data.Repositories;
using MDMS.Models;

namespace MDMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUser _user;

        public UserController(IUser user)
        {
            _user = user;
        }

        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _user.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("GetByRole/{role}")]
        public async Task<IActionResult> GetUsersByRole(string role)
        {
            var users = await _user.GetByRoleAsync(role);
            if (users == null || !users.Any())
                return NotFound($"No users found with role: {role}");

            return Ok(users);
        }

        [HttpGet("GetByUserId/{userid}")]
        public async Task<IActionResult> GetUsersByUserId(string userid)
        {
            var users = await _user.GetByUserIdAsync(userid);
            if (users == null || !users.Any())
                return NotFound($"No users found with user ID containing: {userid}");

            return Ok(users);
        }

        [HttpGet("GetByName/{name}")]
        public async Task<IActionResult> GetUserByName(string name)
        {
            var user = await _user.GetByNameAsync(name);
            if (user == null)
                return NotFound($"User with name: {name} not found.");

            return Ok(user);
        }



        [HttpPost("CreateUser")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            if (user == null)
                return BadRequest("User data is required.");

            try
            {
                var createdUser = await _user.CreateAsync(user);
                return Ok(createdUser);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while creating user: {ex.Message}");
            }
        }



        [HttpPut("UpdateUser/{userId}")]
        public async Task<IActionResult> UpdateUser(string userId, [FromBody] UserDTO userDTO)
        {
            if (userDTO == null || userId != userDTO.UserId)
                return BadRequest("User ID mismatch.");

            var updatedUser = await _user.UpdateAsync(userId, userDTO);
            if (updatedUser == null)
                return NotFound($"User with ID {userId} not found.");

            return Ok(updatedUser);
        }

        [HttpDelete("Delete/{userId}")]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var isDeleted = await _user.DeleteAsync(userId);
            if (!isDeleted)
                return NotFound($"User with ID {userId} not found.");

            return Ok($"User with ID {userId} deleted successfully.");
        }
    }
}