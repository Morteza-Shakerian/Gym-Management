using GymManagement.Domain;

namespace GymManagement.Application;

public class DashboardService(
    IRepository<Member> members,
    IRepository<Trainer> trainers,
    IRepository<MemberSubscription> subs)
{
    public async Task<DashboardDto> GetAsync(long gymId)
    {
        var today = SubscriptionService.Today();
        var soon = today.AddDays(7);

        var memberIds = (await members.ListAsync(x => x.GymId == gymId)).Select(x => x.Id).ToHashSet();

        return new(
            await members.CountAsync(x => x.GymId == gymId),
            await members.CountAsync(x => x.GymId == gymId && x.IsActive),
            await trainers.CountAsync(x => x.GymId == gymId && x.IsActive),
            await subs.CountAsync(x =>
                memberIds.Contains(x.MemberId) && !x.IsCancelled && x.StartDate <= today && x.EndDate > today),
            await subs.CountAsync(x =>
                memberIds.Contains(x.MemberId) && !x.IsCancelled && x.StartDate <= today && x.EndDate > today &&
                x.EndDate <= soon),
            await subs.CountAsync(x => memberIds.Contains(x.MemberId) && !x.IsCancelled && x.EndDate <= today));
    }
}