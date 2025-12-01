using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shared.Common;

public abstract class AggregateRoot<TId> : Entity<TId>
{
  private readonly List<object> _domainEvents = new();
  public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

  protected AggregateRoot() { }
  protected AggregateRoot(TId id) : base(id) { }
  protected void AddDomainEvent(object domainEvent) => _domainEvents.Add(domainEvent);
  public void ClearDomainEvents() => _domainEvents.Clear();
}