namespace GymManagement.Domain;

public abstract class Entity
{
    public long Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; protected set; }
    public void MarkUpdated() => UpdatedAt = DateTime.UtcNow;
}
