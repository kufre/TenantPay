

namespace Shared.Messaging.Interfaces;

public interface IMessageHandler<TMessage> where TMessage : class
{
  Task HandleAsync(TMessage message, CancellationToken cancellationToken = default);
}
