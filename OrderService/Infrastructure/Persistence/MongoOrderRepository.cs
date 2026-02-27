using MongoDB.Driver;
using OrderService.Domain.Entities;
using OrderService.Domain.Interfaces;

namespace OrderService.Infrastructure.Persistence
{
    public class MongoOrderRepository : IOrderRepository
    {
        private readonly IMongoCollection<Order> _ordersCollection;

        public MongoOrderRepository(IMongoDatabase database)
        {
            // This will automatically create a collection named "Orders" 
            // the first time you insert a document into it.
            _ordersCollection = database.GetCollection<Order>("Orders");
        }

        public async Task AddAsync(Order order)
        {
            await _ordersCollection.InsertOneAsync(order);
        }

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _ordersCollection.Find(o => o.Id == id).FirstOrDefaultAsync();
        }
    }
}
