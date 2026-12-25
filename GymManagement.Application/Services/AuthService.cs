using GymManagement.Domain;
using Microsoft.Extensions.Options;

namespace GymManagement.Application;

public class AuthService(
    IRepository<AdminUser> users,
    IRepository<RefreshToken> tokens,
    IRepository<Gym> gyms,
    IPasswordService pw,
    ITokenService ts,
    IOptions<JwtSettings> jwtOptions)
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public async Task<AuthResponse> LoginAsync(LoginRequest r)
    {
        var u = (await users.ListAsync(x => x.UserName == r.UserName)).FirstOrDefault();
        if (u == null || !u.IsActive || !pw.Verify(u.PasswordHash, r.Password))
            throw new AppException(401, "نام کاربری یا رمز عبور اشتباه است");
        return await IssueAsync(u);
    }

    public async Task<AuthResponse> RefreshAsync(string raw)
    {
        var hash = ts.HashToken(raw);
        var t = (await tokens.ListAsync(x => x.TokenHash == hash)).FirstOrDefault()
                ?? throw new AppException(401, "توکن نامعتبر است");
        if (t.RevokedAt != null)
        {
            foreach (var a in await tokens.ListAsync(x => x.AdminUserId == t.AdminUserId && x.RevokedAt == null))
                a.Revoke();
            await tokens.SaveAsync();
            throw new AppException(401, "استفادهٔ مجدد از توکن تشخیص داده شد؛ دوباره وارد شوید");
        }

        if (!t.IsActive) throw new AppException(401, "توکن منقضی شده است");
        var u = await users.GetAsync(t.AdminUserId);
        if (u == null || !u.IsActive) throw new AppException(401, "کاربر نامعتبر است");
        t.Revoke();
        return await IssueAsync(u);
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest r)
    {
        var name = r.UserName.Trim();
        if (await users.AnyAsync(x => x.UserName == name))
            throw new AppException(409, "این نام کاربری قبلاً ثبت شده است");

        var gym = new Gym(r.GymName, r.GymAddress);
        gyms.Add(gym);
        await gyms.SaveAsync();

        var admin = new AdminUser(name, pw.Hash(r.Password), gym.Id);
        users.Add(admin);
        await users.SaveAsync();

        return new RegisterResponse(admin.UserName, gym.Name);
    }

    public async Task LogoutAsync(long adminUserId, string raw)
    {
        var hash = ts.HashToken(raw);
        var t = (await tokens.ListAsync(x => x.TokenHash == hash && x.AdminUserId == adminUserId)).FirstOrDefault();
        if (t == null) return;
        t.Revoke();
        await tokens.SaveAsync();
    }

    public async Task LogoutAllAsync(long adminUserId)
    {
        foreach (var t in await tokens.ListAsync(x => x.AdminUserId == adminUserId && x.RevokedAt == null))
            t.Revoke();
        await tokens.SaveAsync();
    }

    public async Task EnsureAdminAsync(string userName, string password)
    {
        if (await users.AnyAsync(x => x.UserName == userName)) return;
        var gym = new Gym("باشگاه پیش‌فرض", "نامشخص");
        gyms.Add(gym);
        await gyms.SaveAsync();
        users.Add(new AdminUser(userName, pw.Hash(password), gym.Id));
        await users.SaveAsync();
    }

    private async Task<AuthResponse> IssueAsync(AdminUser u)
    {
        var access = ts.CreateAccessToken(u, out var exp);
        var raw = ts.NewRefreshToken();
        tokens.Add(new RefreshToken(u.Id, ts.HashToken(raw), DateTime.UtcNow.AddDays(_jwt.RefreshDays)));
        await tokens.SaveAsync();
        var gym = await gyms.GetAsync(u.GymId);
        return new(access, raw, exp, u.UserName, gym?.Name ?? "—");
    }
}