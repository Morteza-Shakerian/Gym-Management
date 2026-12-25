using GymManagement.Domain;
using System.Linq.Expressions;

namespace GymManagement.Application;

public class SubscriptionService(
    IRepository<MemberSubscription> subs,
    IRepository<Member> members,
    IRepository<MembershipPlan> plans)
{
    public static DateOnly Today() => DateOnly.FromDateTime(DateTime.Now);

    private static SubscriptionDto Map(MemberSubscription s, Dictionary<long, string> names, DateOnly today) =>
        new(s.Id, s.MemberId, names.GetValueOrDefault(s.MemberId, "—"), s.PlanId, s.PlanNameSnapshot, s.PriceSnapshot,
            s.StartDate, s.EndDate, s.GetStatus(today).ToString(), s.CreatedAt, s.UpdatedAt);

    public async Task<List<SubscriptionDto>> ListAsync(long gymId, long? memberId)
    {
        var gymMembers = await members.ListAsync(x => x.GymId == gymId);
        var gymMemberIds = gymMembers.Select(x => x.Id).ToHashSet();

        Expression<Func<MemberSubscription, bool>> p = memberId != null
            ? x => x.MemberId == memberId
            : x => gymMemberIds.Contains(x.MemberId);
        var list = (await subs.ListAsync(p)).Where(x => gymMemberIds.Contains(x.MemberId)).ToList();

        var names = gymMembers.ToDictionary(m => m.Id, m => m.FirstName + " " + m.LastName);
        var today = Today();
        return list.OrderByDescending(x => x.CreatedAt).Select(x => Map(x, names, today)).ToList();
    }

    public async Task<SubscriptionDto> CreateAsync(long gymId, CreateSubscriptionRequest r)
    {
        var m = await members.GetAsync(r.MemberId);
        if (m == null || m.GymId != gymId) throw new AppException(404, "عضو یافت نشد");
        if (!m.IsActive) throw new AppException(400, "برای عضو غیرفعال نمی‌توان اشتراک ثبت کرد");
        var p = await plans.GetAsync(r.PlanId) ?? throw new AppException(404, "پلن یافت نشد");
        if (!p.IsActive) throw new AppException(400, "پلن غیرفعال را نمی‌توان به عضو جدید داد");
        var start = r.StartDate ?? Today();
        var end = start.AddDays(p.DurationDays);
        var memberId = m.Id;
        if (await subs.AnyAsync(x =>
                x.MemberId == memberId && !x.IsCancelled && x.StartDate < end && x.EndDate > start))
            throw new AppException(409, "این عضو در همین بازهٔ زمانی اشتراک لغونشدهٔ دیگری دارد");
        var sub = new MemberSubscription(m.Id, p, start);
        subs.Add(sub);
        await subs.SaveAsync();
        return Map(sub, new() { [m.Id] = m.FirstName + " " + m.LastName }, Today());
    }

    public async Task<SubscriptionDto> CancelAsync(long gymId, long id)
    {
        var s = await subs.GetAsync(id) ?? throw new AppException(404, "اشتراک یافت نشد");
        var m = await members.GetAsync(s.MemberId);
        if (m == null || m.GymId != gymId) throw new AppException(404, "اشتراک یافت نشد");
        s.Cancel();
        await subs.SaveAsync();
        return Map(s, new() { [s.MemberId] = m.FirstName + " " + m.LastName }, Today());
    }
}