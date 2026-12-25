using GymManagement.Application;
using Microsoft.AspNetCore.Identity;

namespace GymManagement.Infrastructure;

public class PasswordHasher : IPasswordService
{
    private readonly PasswordHasher<string> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword("", password);

    public bool Verify(string hash, string password) =>
        _hasher.VerifyHashedPassword("", hash, password) != PasswordVerificationResult.Failed;
}