using LaundryApi.Models;

namespace LaundryApi.Interface
{
    public interface IJwtTokenGenerator
    {
        (string Token, DateTime ExpiresAt) Generate(AppUser user);
    }
}

