
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MDMS.Models;
using MDMS.Data;

namespace MDMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MdmsContext _context;

        public AuthController(IConfiguration configuration, MdmsContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel user)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(user.UserId) || string.IsNullOrEmpty(user.Password))
                {
                    return BadRequest("UserId and Password are required");
                }

                // Find user in database - without including Consumer initially
                var dbUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == user.UserId);

                // Check if user exists and password matches
                if (dbUser == null || dbUser.Password != user.Password)
                {
                    return Unauthorized("Invalid UserId or Password");
                }

                long? consumerId = null;

                // Only fetch ConsumerId if user role is Consumer
                if (dbUser.Role == "Consumer")
                {
                    var consumer = await _context.Consumers
                        .Where(c => c.UserId == dbUser.UserId)
                        .Select(c => new { c.ConsumerId })
                        .FirstOrDefaultAsync();

                    if (consumer != null)
                    {
                        consumerId = consumer.ConsumerId;
                    }
                }

                // Generate JWT token with appropriate claims
                var token = GenerateJwtToken(dbUser, consumerId);

                // Prepare response object
                var response = new
                {
                    token,
                    user = new
                    {
                        userId = dbUser.UserId,
                        userName = dbUser.UserName,
                        role = dbUser.Role,
                        consumerId = consumerId // will be null for non-Consumer roles
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        private string GenerateJwtToken(User user, long? consumerId)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            // Add ConsumerId as a claim only if user is a Consumer and consumerId exists
            if (user.Role == "Consumer" && consumerId.HasValue)
            {
                claims.Add(new Claim("ConsumerId", consumerId.Value.ToString()));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["DurationInMinutes"])),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class LoginModel
    {
        public string UserId { get; set; }
        public string Password { get; set; }
    }
}
