namespace GymManagement.Application;

public record SubscriptionDto(
    long Id,
    long MemberId,
    string MemberName,
    long PlanId,
    string PlanName,
    decimal Price,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);