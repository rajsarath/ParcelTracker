namespace NotificationService.Infrastructure.Messaging
{
    public class EventRegistry
    {
        private readonly Dictionary<string, Type> _eventTypes = new();

        public void Register(string eventTypeName, Type eventType)
        {
            _eventTypes[eventTypeName] = eventType;
        }

        public Type? GetEventType(string eventTypeName)
        {
            return _eventTypes.TryGetValue(eventTypeName, out var type) ? type : null;
        }
    }
}
