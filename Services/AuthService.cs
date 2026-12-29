using LaundryApi.Data;
using LaundryApi.DTO;
using LaundryApi.Interface;
using Microsoft.EntityFrameworkCore;

namespace LaundryApi.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IJwtTokenGenerator _jwt;

    public AuthService(AppDbContext db, IJwtTokenGenerator jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
    {
        var user = await _db.AppUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == dto.Username);

        // Semua kegagalan mengembalikan null agar pesan errornya sama
        if (user is null || !user.IsActive) return null;
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash)) return null;

        var (token, expiresAt) = _jwt.Generate(user);

        return new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.UserId,
            Username = user.Username,
            Role = user.Role
        };
    }
}