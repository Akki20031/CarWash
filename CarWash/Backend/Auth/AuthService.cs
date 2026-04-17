using OnDemandCarWash.Api.DTOs.Requests;
using OnDemandCarWash.Api.DTOs.Responses;

namespace OnDemandCarWash.Api.Auth
{
    public class AuthService : IAuthService
    {
        public AuthResponseDto Register(RegisterRequestDto request)
        {
            return new AuthResponseDto { Message = "User registered successfully" };
        }

        public AuthResponseDto Login(LoginRequestDto request)
        {
            return new AuthResponseDto { Message = "Login successful" };
        }
    }
}
