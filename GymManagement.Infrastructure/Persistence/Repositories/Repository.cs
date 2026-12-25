using System.Linq.Expressions;
using GymManagement.Application;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Infrastructure;

public class Repository<T>(GymDbContext db) : IRepository<T> where T : class
{
    public async Task<T?> GetAsync(long id) => await db.Set<T>().FindAsync(id);
    public Task<List<T>> ListAsync(Expression<Func<T, bool>>? p = null) => Q(p).ToListAsync();
    public Task<bool> AnyAsync(Expression<Func<T, bool>> p) => db.Set<T>().AnyAsync(p);
    public Task<int> CountAsync(Expression<Func<T, bool>>? p = null) => Q(p).CountAsync();
    public void Add(T e) => db.Set<T>().Add(e);
    public async Task SaveAsync() => await db.SaveChangesAsync();
    private IQueryable<T> Q(Expression<Func<T, bool>>? p) => p == null ? db.Set<T>() : db.Set<T>().Where(p);
}