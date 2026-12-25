using GymManagement.Domain;
using System.Linq.Expressions;

namespace GymManagement.Application;

public class MemberService(IRepository<Member> repo, IRepository<Trainer> trainers)
{
    private async Task<MemberDto> MapAsync(Member e)
    {
        var trainer = await trainers.GetAsync(e.TrainerId);

        if (trainer == null)
            throw new AppException(404, "مربی یافت نشد");

        return new MemberDto(
            e.Id,
            e.FirstName,
            e.LastName,
            e.PhoneNumber,
            e.IsActive,
            e.GymId,
            e.TrainerId,
            trainer.FirstName + " " + trainer.LastName,
            trainer.CreatedAt,
            trainer.UpdatedAt
        );
    }

    public async Task<List<MemberDto>> ListAsync(long gymId, string? search)
    {
        var s = search?.Trim();

        Expression<Func<Member, bool>> p = string.IsNullOrEmpty(s)
            ? x => x.GymId == gymId
            : x => x.GymId == gymId &&
                   (x.FirstName.Contains(s) ||
                    x.LastName.Contains(s) ||
                    x.PhoneNumber.Contains(s));

        var list = (await repo.ListAsync(p))
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

        var result = new List<MemberDto>();

        foreach (var member in list)
        {
            var dto = await MapAsync(member);
            result.Add(dto);
        }

        return result;
    }

    public async Task<MemberDto> GetAsync(long gymId, long id)
    {
        var member = await Find(gymId, id);
        return await MapAsync(member);
    }

    public async Task<MemberDto> CreateAsync(long gymId, MemberRequest r)
    {
        var phone = r.PhoneNumber.Trim();

        if (await repo.AnyAsync(x => x.PhoneNumber == phone))
            throw new AppException(409, "این شماره موبایل قبلاً ثبت شده است");

        var trainer = await trainers.GetAsync(r.TrainerId);

        if (trainer == null || trainer.GymId != gymId)
            throw new AppException(404, "مربی یافت نشد");

        if (!trainer.IsActive)
            throw new AppException(400, "نمی‌توان عضو جدید را به مربی غیرفعال نسبت داد");

        var e = new Member();

        e.Update(r.FirstName, r.LastName, phone);
        e.AssignGym(gymId);
        e.AssignTrainer(r.TrainerId);

        repo.Add(e);

        await repo.SaveAsync();

        return await MapAsync(e);
    }

    public async Task<MemberDto> UpdateAsync(long gymId, long id, MemberRequest r)
    {
        var e = await Find(gymId, id);
        var phone = r.PhoneNumber.Trim();

        if (await repo.AnyAsync(x => x.PhoneNumber == phone && x.Id != id))
            throw new AppException(409, "این شماره موبایل قبلاً ثبت شده است");

        var trainer = await trainers.GetAsync(r.TrainerId);

        if (trainer == null || trainer.GymId != gymId)
            throw new AppException(404, "مربی یافت نشد");

        e.Update(r.FirstName, r.LastName, phone);
        e.AssignTrainer(r.TrainerId);

        await repo.SaveAsync();

        return await MapAsync(e);
    }

    public async Task<MemberDto> SetActiveAsync(long gymId, long id, bool active)
    {
        var e = await Find(gymId, id);

        e.SetActive(active);

        await repo.SaveAsync();

        return await MapAsync(e);
    }

    private async Task<Member> Find(long gymId, long id)
    {
        var e = await repo.GetAsync(id);

        if (e == null || e.GymId != gymId)
            throw new AppException(404, "مورد یافت نشد");

        return e;
    }
}