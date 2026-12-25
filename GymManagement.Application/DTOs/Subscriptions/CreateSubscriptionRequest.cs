namespace GymManagement.Application;

public record CreateSubscriptionRequest(long MemberId, long PlanId, DateOnly? StartDate);