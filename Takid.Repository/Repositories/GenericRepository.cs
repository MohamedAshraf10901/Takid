using Microsoft.EntityFrameworkCore;
using Takid.Core.Repositories.Contract;
using Takid.Core.Specifications.Contract;
using Takid.Repository.Data;

namespace Takid.Repository.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly TakidDbContext _context;

    public GenericRepository(TakidDbContext context)
        => _context = context;

    public async Task<T?> GetByIdAsync(int id)
        => await _context.Set<T>().FindAsync(id);

    public async Task<IEnumerable<T>> GetAllAsync()
        => await _context.Set<T>().ToListAsync();

    public async Task<T?> GetWithSpecAsync(ISpecifications<T> spec)
        => await SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec).FirstOrDefaultAsync();

    public async Task<IEnumerable<T>> GetAllWithSpecAsync(ISpecifications<T> spec)
        => await SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec).ToListAsync();

    public async Task<int> GetCountWithSpecAsync(ISpecifications<T> spec)
        => await SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec).CountAsync();

    public async Task AddAsync(T entity)
        => await _context.Set<T>().AddAsync(entity);

    public void Update(T entity)
        => _context.Set<T>().Update(entity);

    public void Delete(T entity)
        => _context.Set<T>().Remove(entity);
}
