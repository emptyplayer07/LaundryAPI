using LaundryApi.Data;
using LaundryApi.DTO;
using LaundryApi.Interface;
using LaundryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LaundryApi.Services;

public class AppUserService : IAppUserService
{
    private readonly AppDbContext _db;

    public AppUserService(AppDbContext db) => _db = db;

    public async Task<List<AppUserResponseDto>> GetAllAsync()
    {
        return await _db.AppUsers
            .AsNoTracking()
            .OrderBy(u => u.Username)
            .Select(u => ToDto(u))
            .ToListAsync();
    }

    public async Task<AppUserResponseDto?> GetByIdAsync(Guid id)
    {
        var user = await _db.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == id);
        return user is null ? null : ToDto(user);
    }

    public async Task<AppUserResponseDto> CreateAsync(AppUserCreateDto dto)
    {
        var now = DateTime.UtcNow;
        var user = new AppUser
        {
            UserId = Guid.NewGuid(),
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.AppUsers.Add(user);
        await _db.SaveChangesAsync();
        return ToDto(user);
    }

    public async Task<AppUserResponseDto?> UpdateAsync(Guid id, AppUserUpdateDto dto)
    {
        var user = await _db.AppUsers.FindAsync(id);
        if (user is null) return null;

        user.Username = dto.Username;
        user.Role = dto.Role;
        user.IsActive = dto.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(dto.Password))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        await _db.SaveChangesAsync();
        return ToDto(user);
    }

    // Soft delete: user tidak dihapus, hanya dinonaktifkan,
    // karena tabel customers memiliki foreign key ke app_users.
    public async Task<bool> DeactivateAsync(Guid id)
    {
        var user = await _db.AppUsers.FindAsync(id);
        if (user is null) return false;

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    // Konversi Model -> DTO
    private static AppUserResponseDto ToDto(AppUser u) => new()
    {
        UserId = u.UserId,
        Username = u.Username,
        Role = u.Role,
        IsActive = u.IsActive,
        CreatedAt = u.CreatedAt,
        UpdatedAt = u.UpdatedAt
    };
}