using System.Threading.Tasks;
using Domain.Dto;
using Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace Controller
{
    [ApiController]
    public class LoginController: ControllerBase
    {
        private LoginService _loginService;
        private TokenService _tokenService;
        public LoginController(LoginService loginService, TokenService tokenService)
        {
            _loginService = loginService;
            _tokenService = tokenService;
        }
        
        [AllowAnonymous]
        [HttpGet("login")]
        public async Task<IActionResult> Login(string Email)
        {
            try
            {
                var result = await _loginService.VerifyUser(Email);
                if(result != null)
                {
                    var accessToken = _tokenService.GenerateAccessToken(Email.ToLower());
                    var response = new LoginResponseDto { AccessToken = accessToken, UserName = Email};
                    return Ok(response);
                }
                return StatusCode(404, "User not found!");
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("signup")]
        public async Task<IActionResult> AddNewUser(User user)
        {
            try
            {
                var result = await _loginService.Adduser(user);
                if(result != null)
                {
                    return Ok(result + " Added successfully!");
                }
                return StatusCode(500, "couldn't add user: " + result);
            } catch(Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var result = _loginService.GetAllusers();
                if(result != null)
                {
                    return Ok(result);
                }
                return StatusCode(404, "User not found!");
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("verify/email")]
        public async Task<IActionResult> VerifyEmail(string Email)
        {
            try
            {
                var result = await _loginService.VerifyUser(Email);
                if(result != null)
                {
                    return Ok("User found!");
                }
                return StatusCode(404, "User not found!");
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}