using GymManagement.Domain;

namespace GymManagement.Application;

public class PlanService(IRepository<MembershipPlan> repo)
{
    private static PlanDto Map(MembershipPlan p) =>
        new(p.Id, p.Name, p.DurationDays, p.Price, p.IsActive, p.CreatedAt, p.UpdatedAt);

    public async Task<List<PlanDto>> ListAsync() =>
        (await repo.ListAsync()).OrderByDescending(x => x.CreatedAt).Select(Map).ToList();

    public async Task<PlanDto> CreateAsync(PlanRequest r)
    {
        var name = r.Name.Trim();
        if (await repo.AnyAsync(x => x.Name == name)) throw new AppException(409, "پلنی با این نام وجود دارد");
        var p = new MembershipPlan();
        p.Update(name, r.DurationDays, r.Price);
        repo.Add(p);
        await repo.SaveAsync();
        return Map(p);
    }

    public async Task<PlanDto> UpdateAsync(long id, PlanRequest r)
    {
        var p = await Find(id);
        var name = r.Name.Trim();
        if (await repo.AnyAsync(x => x.Name == name && x.Id != id))
            throw new AppException(409, "پلنی با این نام وجود دارد");
        p.Update(name, r.DurationDays, r.Price);
        await repo.SaveAsync();
        return Map(p);
    }

    public async Task<PlanDto> SetActiveAsync(long id, bool active)
    {
        var p = await Find(id);
        p.SetActive(active);
        await repo.SaveAsync();
        return Map(p);
    }

    private async Task<MembershipPlan> Find(long id) =>
        await repo.GetAsync(id) ?? throw new AppException(404, "پلن یافت نشد");
}