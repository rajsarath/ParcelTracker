using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OrderService.Domain.Entities
{
    public class Order
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)] // Store Guids as strings in Mongo
        public Guid Id { get; private set; }
        public Guid CustomerId { get; private set; }
        public DateTime OrderDate { get; private set; }
        public decimal TotalAmount { get; private set; }
        // Add other fields like OrderItems list, Address, etc.

        // Private constructor for serialization tools
        private Order() { }

        // Public constructor to enforce business rules on creation
        public Order(Guid customerId, decimal totalAmount)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("Invalid Customer");
            if (totalAmount <= 0) throw new ArgumentException("Total must be positive");

            Id = Guid.NewGuid();
            CustomerId = customerId;
            TotalAmount = totalAmount;
            OrderDate = DateTime.UtcNow;
        }
    }
}
