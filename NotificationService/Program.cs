using System.Reflection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using NotificationService.Features.OrderNotifications;
using NotificationService.Infrastructure.Messaging;
using static NotificationService.Shared.IIntegrationEvent;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// Add this near your other service registrations
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});
var eventRegistry = new EventRegistry();
// Use the type itself to ensure we get the right Assembly, 
// even if it's in a different project/folder.
var assembly = typeof(OrderCreatedIntegrationEvent).Assembly;

var eventTypes = assembly.GetTypes()
    .Where(t => t.GetCustomAttribute<EventSubscriptionAttribute>() != null && !t.IsInterface);

foreach (var type in eventTypes)
{
    var attr = type.GetCustomAttribute<EventSubscriptionAttribute>();
    // Debugging Tip: Add a Console.WriteLine here to see if it's actually finding it!
    Console.WriteLine($"[Registry] Found Event: {attr.EventTypeName} maps to {type.Name}");
    eventRegistry.Register(attr.EventTypeName, type);
}
//// --- BUILD THE DYNAMIC EVENT REGISTRY ---
//var eventRegistry = new EventRegistry();
//var assembly = Assembly.GetExecutingAssembly();

//// Scan for any class/struct that has the EventSubscriptionAttribute
//var eventTypes = assembly.GetTypes()
//    .Where(t => t.GetCustomAttribute<EventSubscriptionAttribute>() != null);

//foreach (var type in eventTypes)
//{
//    var attribute = type.GetCustomAttribute<EventSubscriptionAttribute>();
//    if (attribute != null)
//    {
//        eventRegistry.Register(attribute.EventTypeName, type);
//    }
//}

// Register it as a Singleton so the Kafka worker can use it
builder.Services.AddSingleton(eventRegistry);

// ----------------------------------------

builder.Services.AddHostedService<KafkaConsumerWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
