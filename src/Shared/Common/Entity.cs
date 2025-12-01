

namespace Shared.Common;

public abstract class Entity<TId>
{
  public TId Id { get; protected set; }
  public DateTime CreatedAt { get; protected set; }
  public DateTime UpdatedAt { get; protected set; }

  protected Entity()
  {
    CreatedAt = DateTime.UtcNow;
    UpdatedAt = DateTime.UtcNow;
  }

  protected Entity(TId id)
  {
    Id = id;
    CreatedAt = DateTime.UtcNow;
    UpdatedAt = DateTime.UtcNow;
  }

  public void Touch()
  {
    UpdatedAt = DateTime.UtcNow;
  }

  public override bool Equals(object obj)
  {
    if (obj == null || obj.GetType() != GetType()) return false;
    var other = (Entity<TId>)obj;
    return Id.Equals(other.Id);
  }

  public override int GetHashCode() => Id.GetHashCode();

  public static bool operator ==(Entity<TId> a, Entity<TId> b)
  {
    if (ReferenceEquals(a, b)) return true;
    if (a is null || b is null) return false;
    return a.Equals(b);
  }

  public static bool operator !=(Entity<TId> a, Entity<TId> b) => !(a == b);
}