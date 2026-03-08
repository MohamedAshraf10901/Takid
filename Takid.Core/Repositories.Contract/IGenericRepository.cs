using Takid.Core.Specifications.Contract;

namespace Takid.Core.Repositories.Contract;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();

    // Specification Pattern - نفس Talabat
    Task<T?> GetWithSpecAsync(ISpecifications<T> spec);
    Task<IEnumerable<T>> GetAllWithSpecAsync(ISpecifications<T> spec);
    Task<int> GetCountWithSpecAsync(ISpecifications<T> spec);

    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}
