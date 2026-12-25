namespace GymManagement.Domain;

public class RefreshToken : Entity
{
    public long AdminUserId { get; private set; }
    public string TokenHash { get; private set; } = "";
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    private RefreshToken() { }
    public RefreshToken(long userId, string hash, DateTime expiresAt) { AdminUserId = userId; TokenHash = hash; ExpiresAt = expiresAt; }
    public bool IsActive => RevokedAt == null && ExpiresAt > DateTime.UtcNow;
    public void Revoke() => RevokedAt ??= DateTime.UtcNow;
}
