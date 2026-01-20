using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace RetailManagementSystem.Infrastructure.Messaging;

/// <summary>
/// Base class for Kafka consumers
/// </summary>
public abstract class KafkaConsumerBase<TMessage> : BackgroundService where TMessage : class
{
	private readonly IConsumer<string, string> _consumer;
	private readonly string _topic;
	private readonly ILogger _logger;
	private readonly JsonSerializerOptions _jsonOptions;

	protected KafkaConsumerBase(
		IConfiguration configuration,
		string topic,
		string groupId,
		ILogger logger)
	{
		_topic = topic;
		_logger = logger;
		_jsonOptions = new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			PropertyNameCaseInsensitive = true
		};

		var bootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092";

		var config = new ConsumerConfig
		{
			BootstrapServers = bootstrapServers,
			GroupId = groupId,
			AutoOffsetReset = AutoOffsetReset.Earliest,
			EnableAutoCommit = false,
			EnablePartitionEof = true
		};

		_consumer = new ConsumerBuilder<string, string>(config).Build();
		_logger.LogInformation("Kafka consumer initialized for topic {Topic} with group {GroupId}", topic, groupId);
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		await Task.Yield(); // Ensure we don't block startup

		_consumer.Subscribe(_topic);
		_logger.LogInformation("Started consuming from topic {Topic}", _topic);

		try
		{
			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					var consumeResult = _consumer.Consume(TimeSpan.FromMilliseconds(100));

					if (consumeResult == null || consumeResult.IsPartitionEOF)
					{
						continue;
					}

					_logger.LogDebug(
						"Received message from topic {Topic}, partition {Partition}, offset {Offset}",
						_topic, consumeResult.Partition.Value, consumeResult.Offset.Value);

					var message = JsonSerializer.Deserialize<TMessage>(consumeResult.Message.Value, _jsonOptions);

					if (message != null)
					{
						await ProcessMessageAsync(message, stoppingToken);
						_consumer.Commit(consumeResult);
					}
				}
				catch (ConsumeException ex)
				{
					_logger.LogError(ex, "Error consuming message from topic {Topic}", _topic);
				}
				catch (JsonException ex)
				{
					_logger.LogError(ex, "Error deserializing message from topic {Topic}", _topic);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Error processing message from topic {Topic}", _topic);
				}
			}
		}
		finally
		{
			_consumer.Close();
			_consumer.Dispose();
			_logger.LogInformation("Stopped consuming from topic {Topic}", _topic);
		}
	}

	protected abstract Task ProcessMessageAsync(TMessage message, CancellationToken cancellationToken);
}
