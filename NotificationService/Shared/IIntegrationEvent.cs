using MediatR;

namespace NotificationService.Shared
{
    public interface IIntegrationEvent
    {
        // A marker interface for all incoming Kafka events
        public interface IIntegrationEvent : INotification
        {
        }

        // An attribute to map the C# class to the public contract string
        [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
        public class EventSubscriptionAttribute : Attribute
        {
            public string EventTypeName { get; }
            public EventSubscriptionAttribute(string eventTypeName)
            {
                EventTypeName = eventTypeName;
            }
        }
    }
}
