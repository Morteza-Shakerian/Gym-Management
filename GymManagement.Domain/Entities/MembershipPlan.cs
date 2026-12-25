namespace GymManagement.Domain;

public class MembershipPlan : Entity
{
    public string Name { get; private set; } = "";
    public int DurationDays { get; private set; }
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; } = true;
    public void Update(string name, int days, decimal price) { Name = name.Trim(); DurationDays = days; Price = price; }
    public void SetActive(bool value) => IsActive = value;
}
