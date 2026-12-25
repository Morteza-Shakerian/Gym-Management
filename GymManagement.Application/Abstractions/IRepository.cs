using System.Linq.Expressions;

namespace GymManagement.Application;

public interface IRepository<T> where T : class
{
    Task<T?> GetAsync(long id);
    Task<List<T>> ListAsync(Expression<Func<T, bool>>? predicate = null);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    void Add(T entity);
    Task SaveAsync();
}