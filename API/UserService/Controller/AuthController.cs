using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserService.DTO;
using UserService.Services;
namespace UserService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IUserServices _userService;
        public AuthController(IConfiguration configuration, IUserServices userService)
        {
                _configuration = configuration;
            _userService = userService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest loginRequest)
        {
           
            var userDetails=_userService.GetByUsername(loginRequest.Username);
            if (userDetails != null && (loginRequest.Username ==userDetails.Username && loginRequest.Password == userDetails.PasswordHash))
            {

                var claims = new[]
                {
                        new Claim(ClaimTypes.Name, loginRequest.Username),
                        new Claim(ClaimTypes.Role,userDetails.Role)
                      };

                        var key = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

                        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                        var token = new JwtSecurityToken(
                            issuer: _configuration["Jwt:Issuer"],
                            audience: _configuration["Jwt:Audience"],
                            claims: claims,
                            expires: DateTime.Now.AddMinutes(
                                Convert.ToDouble(_configuration["Jwt:ExpireMinutes"])),
                            signingCredentials: creds
                        );

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token)
                });
            }
            else
            {
                return BadRequest();
            }
        }
    }
}
