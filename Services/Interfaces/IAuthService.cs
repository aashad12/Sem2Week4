using Sem2Week4.Dto.Request;
using Sem2Week4.Dto.Response;

namespace Sem2Week4.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<RegistrationResponse> RegisterUserAsync(RegisterUserDto registerUserDto);

        public Task<LoginResponse> Login(LoginDto loginDto);
        
        
    }
}
