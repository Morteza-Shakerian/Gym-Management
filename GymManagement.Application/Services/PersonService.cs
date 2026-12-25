using GymManagement.Domain;
using System.Linq.Expressions;

namespace GymManagement.Application;

public class PersonService<T>(IRepository<T> repo) where T : Person, new()
{
    private static PersonDto Map(T e) => new(e.Id, e.FirstName, e.LastName, e.PhoneNumber, e.IsActive, e.GymId, e.CreatedAt, e.UpdatedAt);

    public async Task<List<PersonDto>> ListAsync(long gymId, string? search)
    {
        var s = search?.Trim();
        Expression<Func<T, bool>> p = string.IsNullOrEmpty(s)
            ? x => x.GymId == gymId
            : x => x.GymId == gymId && (x.FirstName.Contains(s) || x.LastName.Contains(s) || x.PhoneNumber.Contains(s));
        return (await repo.ListAsync(p)).OrderByDescending(x => x.CreatedAt).Select(Map).ToList();
    }

    public async Task<PersonDto> GetAsync(long gymId, long id) => Map(await Find(gymId, id));

    public async Task<PersonDto> CreateAsync(long gymId, PersonRequest r)
    {
        var phone = r.PhoneNumber.Trim();
        if (await repo.AnyAsync(x => x.PhoneNumber == phone)) throw new AppException(409, "این شماره موبایل قبلاً ثبت شده است");
        var e = new T();
        e.Update(r.FirstName, r.LastName, phone);
        e.AssignGym(gymId);
        repo.Add(e);
        await repo.SaveAsync();
        return Map(e);
    }

    public async Task<PersonDto> UpdateAsync(long gymId, long id, PersonRequest r)
    {
        var e = await Find(gymId, id);
        var phone = r.PhoneNumber.Trim();
        if (await repo.AnyAsync(x => x.PhoneNumber == phone && x.Id != id)) throw new AppException(409, "این شماره موبایل قبلاً ثبت شده است");
        e.Update(r.FirstName, r.LastName, phone);
        await repo.SaveAsync();
        return Map(e);
    }

    public async Task<PersonDto> SetActiveAsync(long gymId, long id, bool active)
    {
        var e = await Find(gymId, id);
        e.SetActive(active);
        await repo.SaveAsync();
        return Map(e);
    }

    private async Task<T> Find(long gymId, long id)
    {
        var e = await repo.GetAsync(id);
        if (e == null || e.GymId != gymId) throw new AppException(404, "مورد یافت نشد");
        return e;
    }
}
