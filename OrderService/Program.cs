using System.Reflection;
using Carter;
using Confluent.Kafka;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using OrderService.Domain.Interfaces;
using OrderService.Infrastructure.Messaging;
using OrderService.Infrastructure.Persistence;
using SharedKernel.Interfaces;


// This must be set before any MongoDB operations occur
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCarter();

// 2. Add MediatR (scans current assembly for handlers)
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));


// --- Register Infrastructure (Use Environment Variables in Azure) ---
// Read required configuration values and fail fast if missing to avoid CS8600.
// Throws InvalidOperationException with a clear message so the issue is diagnosable.
string mongoConnectionString = builder.Configuration.GetConnectionString("MongoDb")
    ?? throw new InvalidOperationException("Configuration value 'ConnectionStrings:MongoDb' is missing.");

string mongoDbName = builder.Configuration["MongoDbSettings:DatabaseName"]
    ?? throw new InvalidOperationException("Configuration value 'MongoDbSettings:DatabaseName' is missing.");

// MongoDB Injection
builder.Services.AddSingleton<IMongoClient>(sp => new MongoClient(mongoConnectionString));
builder.Services.AddScoped<IMongoDatabase>(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(mongoDbName));
builder.Services.AddScoped<IOrderRepository, MongoOrderRepository>();

var bootstrapServers = builder.Configuration["KafkaSettings:BootstrapServers"]
    ?? throw new InvalidOperationException("Configuration value 'KafkaSettings:BootstrapServers' is missing.");

var defaultTopic = builder.Configuration["KafkaSettings:DefaultTopic"] ?? "default-topic";

// Extract the dictionary from appsettings.json. 
// If it's missing, default to an empty dictionary so we don't crash.
var topicRoutingMap = builder.Configuration
    .GetSection("KafkaSettings:TopicRouting")
    .Get<Dictionary<string, string>>() ?? new Dictionary<string, string>();

var producerConfig = new ProducerConfig
{
    BootstrapServers = bootstrapServers,
    Acks = Acks.All
};

// Register the EventBus with the routing map
builder.Services.AddSingleton<IEventBus>(sp =>
    new KafkaEventBusPublisher(producerConfig, topicRoutingMap, defaultTopic));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// 3. Map all Carter endpoints (replaces app.MapControllers)
app.MapCarter();

app.Run();
