namespace ELearning.Domain.Common;

/// <summary>
/// Base entity class for all domain entities
/// </summary>
public abstract class BaseEntity<TKey> : IEntity<TKey> where TKey : struct
{
    public TKey Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; } = false;
}

/// <summary>
/// Base entity class with int key
/// </summary>
public abstract class BaseEntity : BaseEntity<int>
{
}
