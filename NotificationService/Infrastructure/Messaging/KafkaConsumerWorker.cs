using System.Text;
using System.Text.Json;
using Confluent.Kafka;
using MediatR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NotificationService.Features.OrderNotifications;

namespace NotificationService.Infrastructure.Messaging
{
    public class KafkaConsumerWorker : BackgroundService
    {
        private readonly string _bootstrapServers;
        private readonly string _groupId;
        private readonly List<string> _topics;
        private readonly ILogger<KafkaConsumerWorker> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly EventRegistry _eventRegistry;

        public KafkaConsumerWorker(
            EventRegistry eventRegistry,
            IConfiguration configuration,
            ILogger<KafkaConsumerWorker> logger,
            IServiceProvider serviceProvider) // Inject ServiceProvider to create scopes for MediatR
        {
            _eventRegistry = eventRegistry;
            // Validate required inputs and fail fast with clear messages so fields are guaranteed non-null.
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));
            _bootstrapServers = configuration["KafkaSettings:BootstrapServers"] 
                                ?? throw new InvalidOperationException("Configuration value 'KafkaSettings:BootstrapServers' is required.");
            _groupId = configuration["KafkaSettings:GroupId"] 
                       ?? throw new InvalidOperationException("Configuration value 'KafkaSettings:GroupId' is required.");

            var topics = configuration.GetSection("KafkaSettings:Topics").Get<List<string>>();
            _topics = topics ?? throw new InvalidOperationException("Configuration section 'KafkaSettings:Topics' is required and must contain at least an empty list.");

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Yield();
            var config = new ConsumerConfig
            {
                BootstrapServers = _bootstrapServers,
                GroupId = _groupId,
                AutoOffsetReset = AutoOffsetReset.Earliest, // Read from the beginning if no offset exists
                AllowAutoCreateTopics = true
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();

            // Subscribe to multiple topics at once
            consumer.Subscribe(_topics);
            _logger.LogInformation($"Started consuming from topics: {string.Join(", ", _topics)}");

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        // The impatient method that occasionally throws an exception
                        var consumeResult = consumer.Consume(stoppingToken);

                        if (consumeResult?.Message == null) continue;

                        await ProcessMessageAsync(consumeResult.Message, stoppingToken);
                    }
                    catch (ConsumeException e)
                    {
                        // 1. Trap the "Unknown topic" exception so it doesn't kill the app!
                        Console.WriteLine($"Kafka Warning: {e.Error.Reason}. Retrying in 2 seconds...");

                        // 2. Wait a moment for Kafka to finish creating the topic, then loop again
                        await Task.Delay(2000, stoppingToken);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Graceful shutdown triggered by stopping the application
            }
            finally
            {
                consumer.Close();
            }
        }

        private async Task ProcessMessageAsync(Message<Ignore, string> message, CancellationToken cancellationToken)
        {
            var eventTypeBytes = message.Headers.TryGetLastBytes("eventType", out var bytes) ? bytes : null;
            if (eventTypeBytes == null) return;

            string eventTypeName = Encoding.UTF8.GetString(eventTypeBytes);

            // 1. Look up the C# Type dynamically from the registry
            Type? targetType = _eventRegistry.GetEventType(eventTypeName);

            if (targetType == null)
            {
                _logger.LogWarning($"No subscriber found for event type: {eventTypeName}. Ignoring.");
                return;
            }

            // 2. Deserialize into that dynamic type
            var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var eventObject = JsonSerializer.Deserialize(message.Value, targetType, jsonOptions);

            if (eventObject != null)
            {
                using var scope = _serviceProvider.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                // 3. Publish dynamically using MediatR's object override
                // MediatR will automatically find the correct INotificationHandler<T>
                await mediator.Publish(eventObject, cancellationToken);

                _logger.LogInformation($"Successfully processed {eventTypeName}");
            }
        }
    }
}
