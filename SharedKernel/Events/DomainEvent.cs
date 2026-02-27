using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SharedKernel.Events
{
    public abstract record DomainEvent
    {
        public Guid EventId { get; init; } = Guid.NewGuid();
        public DateTime OccurredOn { get; init; } = DateTime.UtcNow;

        // This is the public contract name that other services will look for.
        // [JsonIgnore] prevents it from being serialized into the message body, 
        // since we only need it for the Kafka Header.
        [JsonIgnore]
        public abstract string EventType { get; }
    }
}
