namespace RetailManagementSystem.Domain.Services;

/// <summary>
/// Interface for publishing messages to a message broker
/// </summary>
public interface IMessagePublisher
{
	Task PublishAsync<T>(string topic, T message, string? key = null, CancellationToken cancellationToken = default) where T : class;
}
