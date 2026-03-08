using System.Collections;
using Takid.Core;
using Takid.Core.Entities;
using Takid.Core.Repositories.Contract;
using Takid.Repository.Data;
using Takid.Repository.Repositories;

namespace Takid.Repository;

public class UnitOfWork : IUnitOfWork
{
    private readonly TakidDbContext _context;
    private Hashtable _repositories = new();

    public UnitOfWork(TakidDbContext context)
        => _context = context;

    public IRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
    {
        var type = typeof(TEntity).Name;
        if (!_repositories.ContainsKey(type))
        {
            var repo = new GenericRepository<TEntity>(_context);
            _repositories.Add(type, repo);
        }
        return (IRepository<TEntity>)_repositories[type]!;
    }

    // Direct access to IGenericRepository (with Spec support)
    public IGenericRepository<TEntity> GenericRepository<TEntity>() where TEntity : class
    {
        var type = typeof(TEntity).Name + "_generic";
        if (!_repositories.ContainsKey(type))
        {
            var repo = new GenericRepository<TEntity>(_context);
            _repositories.Add(type, repo);
        }
        return (IGenericRepository<TEntity>)_repositories[type]!;
    }

    public async Task<int> CompleteAsync()
        => await _context.SaveChangesAsync();

    public async ValueTask DisposeAsync()
        => await _context.DisposeAsync();
}
