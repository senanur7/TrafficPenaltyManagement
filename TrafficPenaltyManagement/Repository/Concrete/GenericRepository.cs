using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TrafficPenaltyManagement.Data;
using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.Repository.Abstract;

namespace TrafficPenaltyManagement.Repository.Concrete;

public class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<TEntity> DbSet;

    public GenericRepository(AppDbContext context)
    {
        Context = context;
        DbSet = context.Set<TEntity>();
    }

    public virtual Task<TEntity?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(
            entity => entity.Id == id,
            cancellationToken);
    }

    public virtual Task<List<TEntity>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return DbSet
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return DbSet.AnyAsync(predicate, cancellationToken);
    }

    public async Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(entity, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        DbSet.Update(entity);
    }

    public void SoftDelete(TEntity entity)
    {
        entity.IsDeleted = true;
        DbSet.Update(entity);
    }

    public IQueryable<TEntity> Query()
    {
        return DbSet.AsQueryable();
    }
}