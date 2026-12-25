namespace GymManagement.Domain;

public class AdminUser : Entity
{
    public string UserName { get; private set; } = "";
    public string PasswordHash { get; private set; } = "";
    public bool IsActive { get; private set; } = true;
    public long GymId { get; private set; }

    private AdminUser() { }

    public AdminUser(string userName, string passwordHash, long gymId)
    {
        UserName = userName;
        PasswordHash = passwordHash;
        GymId = gymId;
    }
}
