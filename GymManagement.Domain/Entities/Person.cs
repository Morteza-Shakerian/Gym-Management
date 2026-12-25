namespace GymManagement.Domain;

public abstract class Person : Entity
{
    public string FirstName { get; private set; } = "";
    public string LastName { get; private set; } = "";
    public string PhoneNumber { get; private set; } = "";
    public bool IsActive { get; private set; } = true;

    public long GymId { get; private set; }

    public void Update(string first, string last, string phone)
    {
        FirstName = first.Trim();
        LastName = last.Trim();
        PhoneNumber = phone.Trim();
    }

    public void AssignGym(long gymId) => GymId = gymId;

    public void SetActive(bool value) => IsActive = value;
}
