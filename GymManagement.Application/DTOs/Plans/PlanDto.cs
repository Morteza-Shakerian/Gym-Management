namespace GymManagement.Application;

public record PlanDto(
    long Id,
    string Name,
    int DurationDays,
    decimal Price,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);