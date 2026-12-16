using LaundryApi.DTO;

namespace LaundryApi.Interface;

public interface IAppUserService
{
    Task<List<AppUserResponseDto>> GetAllAsync();
    Task<AppUserResponseDto?> GetByIdAsync(Guid id);
    Task<AppUserResponseDto> CreateAsync(AppUserCreateDto dto);
    Task<AppUserResponseDto?> UpdateAsync(Guid id, AppUserUpdateDto dto);
    Task<bool> DeactivateAsync(Guid id);
}