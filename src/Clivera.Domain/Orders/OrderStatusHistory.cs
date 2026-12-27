using Clivera.Domain.Users;

namespace Clivera.Domain.Orders
{
    public class OrderStatusHistory
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public Order Order { get; private set; } = null!;
        public OrderStatus Status { get; private set; }
        public DateTime ChangedAt { get; private set; }
        public int ChangedByUserId { get; private set; }
        public User ChangedBy { get; private set; } = null!;

        private OrderStatusHistory() { }

        public OrderStatusHistory(Order order, OrderStatus status, User changedBy)
        {
            Order = order;
            Status = status;
            ChangedAt = DateTime.UtcNow;
            ChangedBy = changedBy;
        }
    }
}
