using OnDemandCarWash.Api.DTOs.Requests;
using OnDemandCarWash.Api.DTOs.Responses;

namespace OnDemandCarWash.Api.Auth
{
    public interface IAuthService
    {
        AuthResponseDto Register(RegisterRequestDto request);
        AuthResponseDto Login(LoginRequestDto request);
    }
}
