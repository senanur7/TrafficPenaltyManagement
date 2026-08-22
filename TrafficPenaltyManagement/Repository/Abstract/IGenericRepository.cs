using System.Linq.Expressions;
using TrafficPenaltyManagement.Models.Entities;

namespace TrafficPenaltyManagement.Repository.Abstract;

/// <summary>
/// Tüm entity sınıfları için ortak veri erişim işlemlerini tanımlar.
/// </summary>
public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<TEntity>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    /// <summary>Kaydı fiziksel olarak silmez, IsDeleted alanını işaretler.</summary>

    void SoftDelete(TEntity entity);

    IQueryable<TEntity> Query();
}