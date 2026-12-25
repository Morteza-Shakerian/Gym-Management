namespace GymManagement.Application;

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAtUtc,
    string UserName,
    string GymName);