namespace GymManagement.Domain;

public class Gym : Entity
{
    public string Name { get; private set; } = "";
    public string Address { get; private set; } = "";

    private Gym() { }

    public Gym(string name, string address)
    {
        Name = name.Trim();
        Address = address.Trim();
    }

    public void Update(string name, string address)
    {
        Name = name.Trim();
        Address = address.Trim();
    }
}
