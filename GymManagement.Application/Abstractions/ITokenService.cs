using GymManagement.Domain;

namespace GymManagement.Application;

public interface ITokenService
{
    string CreateAccessToken(AdminUser user, out DateTime expiresAtUtc);
    string NewRefreshToken();
    string HashToken(string token);
}