using System.ComponentModel.DataAnnotations;

namespace LaundryApi.DTO;

// Data yang dikirim client saat membuat user
public class AppUserCreateDto
{
    [Required, MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Role { get; set; } = string.Empty;
}

// Data yang dikirim client saat mengubah user
public class AppUserUpdateDto
{
    [Required, MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [MinLength(6)]
    public string? Password { get; set; }   // opsional: isi hanya jika ingin ganti password

    [Required, MaxLength(50)]
    public string Role { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}

// Data yang dikembalikan ke client (TANPA password_hash)
public class AppUserResponseDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}