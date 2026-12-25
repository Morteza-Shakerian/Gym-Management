using GymManagement.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace GymManagement.Api.Controllers;

[Route("api/v1/auth")]
public class AuthController(AuthService auth, IConfiguration cfg) : ApiBase
{
    [HttpPost("login"), AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest r) => R(await auth.LoginAsync(r));

    [HttpPost("refresh"), AllowAnonymous]
    public async Task<IActionResult> Refresh(RefreshRequest r) => R(await auth.RefreshAsync(r.RefreshToken));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutRequest r)
    {
        await auth.LogoutAsync(User.GetAdminUserId(), r.RefreshToken);
        return R(null);
    }

    [HttpPost("logout-all")]
    public async Task<IActionResult> LogoutAll()
    {
        await auth.LogoutAllAsync(User.GetAdminUserId());
        return R(null);
    }

    [HttpPost("register"), AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest r)
    {
        if (!cfg.GetValue<bool>("Auth:AllowPublicRegistration"))
            throw new AppException(403, "ثبت‌نام عمومی غیرفعال است");
        return R(await auth.RegisterAsync(r), 201);
    }
}