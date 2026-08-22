namespace TrafficPenaltyManagement.Models.Entities;

/// <summary>
/// Tüm veritabanı varlıklarında bulunan ortak alanları içerir.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Kaydı veritabanından tamamen silmeden silinmiş olarak işaretlemek için kullanılır.
    /// </summary>
    public bool IsDeleted { get; set; }
}