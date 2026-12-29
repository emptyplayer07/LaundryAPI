using LaundryApi.DTO;

namespace LaundryApi.Interface;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);
}