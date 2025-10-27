using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Experimental;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TrainJwtIdentity.DTO;
using TrainJwtIdentity.Model;
using TrainJwtIdentity.Repository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TrainJwtIdentity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;
        public AuthController(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        [Authorize]
        [HttpGet]
        public string Get()
        {
            return ("you are authenticated!");
        }
        [Authorize(Roles ="Admin")]
        [Route("admin")]
        [HttpGet]
        public string GetAdmin()
        {
            return ("you are admin and you can access every thing!");
        }

        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        [HttpPost("register")]
        public async Task<ActionResult<User>> Register([FromBody] UserDto value)
        {
            try
            {
                var result = await _authRepository.Registration(value);
                return Ok(result);
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
        }

        // PUT api/<AuthController>/5
        [HttpPost("Login")]
        public async Task<ActionResult<TokenResponseDTO>> Login([FromBody] UserDto value)
        {
            try
            {
                var result = await _authRepository.Login(value);
                if (result != null)
                    return Ok(result);
                else
                {
                    return BadRequest("invalid email or password");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [Route("refresh")]
        [HttpPost]
        public async Task<ActionResult<TokenResponseDTO>> CreateRefreshToken([FromBody] RefreshTokenResponseDTO value)
        {
            try
            {
                var result = await _authRepository.RefreshTokenAsync(value);
                if (result == null)
                    return BadRequest("invalid refresh Token");
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        // DELETE api/<AuthController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
