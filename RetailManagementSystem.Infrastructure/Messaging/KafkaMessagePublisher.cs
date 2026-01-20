using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RetailManagementSystem.Domain.Services;
using System.Text.Json;

namespace RetailManagementSystem.Infrastructure.Messaging;

public class KafkaMessagePublisher : IMessagePublisher, IDisposable
{
	private readonly IProducer<string, string> _producer;
	private readonly ILogger<KafkaMessagePublisher> _logger;
	private readonly JsonSerializerOptions _jsonOptions;

	public KafkaMessagePublisher(IConfiguration configuration, ILogger<KafkaMessagePublisher> logger)
	{
		_logger = logger;
		_jsonOptions = new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			WriteIndented = false
		};

		var bootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092";

		var config = new ProducerConfig
		{
			BootstrapServers = bootstrapServers,
			Acks = Acks.All,
			EnableIdempotence = true,
			MessageSendMaxRetries = 3,
			RetryBackoffMs = 1000
		};

		_producer = new ProducerBuilder<string, string>(config).Build();
		_logger.LogInformation("Kafka producer initialized with bootstrap servers: {Servers}", bootstrapServers);
	}

	public async Task PublishAsync<T>(string topic, T message, string? key = null, CancellationToken cancellationToken = default) where T : class
	{
		try
		{
			var json = JsonSerializer.Serialize(message, _jsonOptions);
			var kafkaMessage = new Message<string, string>
			{
				Key = key ?? Guid.NewGuid().ToString(),
				Value = json
			};

			var result = await _producer.ProduceAsync(topic, kafkaMessage, cancellationToken);

			_logger.LogInformation(
				"Published message to topic {Topic}, partition {Partition}, offset {Offset}",
				topic, result.Partition.Value, result.Offset.Value);
		}
		catch (ProduceException<string, string> ex)
		{
			_logger.LogError(ex, "Failed to publish message to topic {Topic}", topic);
			throw;
		}
	}

	public void Dispose()
	{
		_producer?.Flush(TimeSpan.FromSeconds(10));
		_producer?.Dispose();
	}
}
