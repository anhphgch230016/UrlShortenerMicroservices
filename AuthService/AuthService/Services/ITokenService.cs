using AuthService.Models;

namespace AuthService.Services;

public interface ITokenService
{
    string GenerateToken(ApplicationUser user);
    bool ValidateToken(string token, out string? userId, out string? email);
}