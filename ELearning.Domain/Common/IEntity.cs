namespace ELearning.Domain.Common;

/// <summary>
/// Base entity interface for all domain entities
/// </summary>
/// <typeparam name="TKey">Type of the primary key</typeparam>
public interface IEntity<TKey> where TKey : struct
{
    TKey Id { get; set; }
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
    bool IsDeleted { get; set; }
}

/// <summary>
/// Default implementation with int key
/// </summary>
public interface IEntity : IEntity<int>
{
}
