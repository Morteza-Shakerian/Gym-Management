namespace GymManagement.Domain;

public class MemberSubscription : Entity
{
    public long MemberId { get; private set; }
    public long PlanId { get; private set; }
    public string PlanNameSnapshot { get; private set; } = "";
    public decimal PriceSnapshot { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public bool IsCancelled { get; private set; }
    private MemberSubscription() { }
    public MemberSubscription(long memberId, MembershipPlan plan, DateOnly start)
    {
        MemberId = memberId; PlanId = plan.Id; PlanNameSnapshot = plan.Name; PriceSnapshot = plan.Price;
        StartDate = start; EndDate = start.AddDays(plan.DurationDays);
    }
    public void Cancel() => IsCancelled = true;
    public SubscriptionStatus GetStatus(DateOnly today) =>
        IsCancelled ? SubscriptionStatus.Cancelled :
        today < StartDate ? SubscriptionStatus.Pending :
        today >= EndDate ? SubscriptionStatus.Expired : SubscriptionStatus.Active;
}
