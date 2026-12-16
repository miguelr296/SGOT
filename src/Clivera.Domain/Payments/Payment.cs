using Clivera.Domain.Orders;

namespace Clivera.Domain.Payments
{
    public class Payment
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public Order Order { get; private set; } = null!;
        public decimal Amount { get; private set; }
        public PaymentMethod Method { get; private set; }
        public DateTime PaidAt { get; private set; }

        private Payment() { }

        internal Payment(Order order, decimal amount, PaymentMethod method, DateTime paidAt)
        {
            Order = order;
            Amount = amount;
            Method = method;
            PaidAt = paidAt;
        } 
    }
}
