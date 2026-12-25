using System.Security.Claims;
using GymManagement.Application;

namespace GymManagement.Api;

public static class ClaimsPrincipalExtensions
{
    public static long GetGymId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("gymId");
        return long.TryParse(value, out var id) ? id : throw new AppException(401, "شناسهٔ باشگاه در توکن معتبر نیست");
    }

    public static long GetAdminUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("sub");
        return long.TryParse(value, out var id) ? id : throw new AppException(401, "شناسهٔ کاربر در توکن معتبر نیست");
    }
}