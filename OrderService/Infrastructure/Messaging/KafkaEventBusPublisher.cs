using System.Text.Json;
using Confluent.Kafka;
using SharedKernel.Events;
using SharedKernel.Interfaces;

namespace OrderService.Infrastructure.Messaging
{
    public class KafkaEventBusPublisher : IEventBus, IDisposable
    {
        private readonly IProducer<Null, string> _producer;
        private readonly Dictionary<string, string> _topicRouting;
        private readonly string _defaultTopic;

        public KafkaEventBusPublisher(
            ProducerConfig config,
            Dictionary<string, string> topicRouting,
            string defaultTopic)
        {
            _producer = new ProducerBuilder<Null, string>(config).Build();
            _topicRouting = topicRouting;
            _defaultTopic = defaultTopic;
        }

        public async Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : DomainEvent
        {
            // 1. Determine the event type name
            string eventTypeName = typeof(T).Name;

            // 2. Look up the target topic, or fall back to the default
            string targetTopic = _topicRouting.TryGetValue(eventTypeName, out var mappedTopic)
                ? mappedTopic
                : _defaultTopic;

            var messageValue = JsonSerializer.Serialize(@event);
            var kafkaMessage = new Message<Null, string>
            {
                Value = messageValue,
                Headers = new Headers
                {
                    { "eventType", System.Text.Encoding.UTF8.GetBytes(eventTypeName) }
                }
            };

            // 3. Publish to the dynamically resolved topic
            await _producer.ProduceAsync(targetTopic, kafkaMessage, cancellationToken);
        }

        public void Dispose()
        {
            // Ensure any unsent messages are flushed before the application shuts down
            _producer.Flush(TimeSpan.FromSeconds(10));
            _producer.Dispose();
        }

    }
}
