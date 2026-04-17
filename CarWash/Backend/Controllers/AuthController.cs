using Microsoft.AspNetCore.Mvc;
using OnDemandCarWash.Api.Auth;
using OnDemandCarWash.Api.DTOs.Requests;

namespace OnDemandCarWash.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterRequestDto request)
        {
            return Ok(_authService.Register(request));
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequestDto request)
        {
            return Ok(_authService.Login(request));
        }
    }
}
